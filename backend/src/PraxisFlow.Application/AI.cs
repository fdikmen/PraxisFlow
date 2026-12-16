using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using FluentValidation;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public sealed record AIToolCall(string Id, string Name, JsonElement Arguments);
public sealed record AIMessage(string Role, string? Content, string? ToolCallId = null, string? ToolName = null, IReadOnlyList<AIToolCall>? ToolCalls = null);
public sealed record AIProviderResponse(string? Text, IReadOnlyList<AIToolCall> ToolCalls);
public sealed class AIProviderException(string message, Exception? inner = null) : Exception(message, inner);
public sealed record AIToolDefinition(string Name, string Description, object Parameters, bool RequiresConfirmation = false);

public interface IAIProvider
{
    Task<AIProviderResponse> CompleteAsync(IReadOnlyList<AIMessage> messages, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct);
}

public interface IAIAssistantService
{
    Task<ChatResponse> ProcessAsync(ChatRequest request, string actor, CancellationToken ct);
}

public sealed class AIAssistantService(IAIProvider provider, IPracticeService practice, IConversationService? conversations = null) : IAIAssistantService
{
    private const int MaxIterations = 5;
    private static readonly IReadOnlyList<AIToolDefinition> Tools =
    [
        new("SearchAvailableAppointments", "Sucht Termine in einem UTC-Zeitraum.", Schema(new { fromUtc = new { type = "string", format = "date-time" }, toUtc = new { type = "string", format = "date-time" }, doctorName = new { type = "string" } }, "fromUtc", "toUtc")),
        new("FindPatient", "Findet einen synthetischen Patienten nach Name.", Schema(new { search = new { type = "string", minLength = 2 } }, "search")),
        new("CreatePatient", "Erstellt einen neuen synthetischen Patienten nach Bestätigung.", Schema(new { firstName = new { type = "string" }, lastName = new { type = "string" }, birthDate = new { type = "string", format = "date" }, email = new { type = "string" }, phone = new { type = "string" } }, "firstName", "lastName", "birthDate", "email", "phone"), true),
        new("CreateAppointment", "Erstellt einen Termin nach Bestätigung und Backend-Validierung.", Schema(new { patientId = new { type = "string", format = "uuid" }, doctorName = new { type = "string" }, startsAtUtc = new { type = "string", format = "date-time" }, endsAtUtc = new { type = "string", format = "date-time" }, reason = new { type = "string" } }, "patientId", "doctorName", "startsAtUtc", "endsAtUtc", "reason"), true),
        new("RescheduleAppointment", "Verschiebt einen Termin nach Bestätigung.", Schema(new { appointmentId = new { type = "string", format = "uuid" }, startsAtUtc = new { type = "string", format = "date-time" }, endsAtUtc = new { type = "string", format = "date-time" } }, "appointmentId", "startsAtUtc", "endsAtUtc"), true),
        new("CancelAppointment", "Sagt einen Termin nach Bestätigung ab.", Schema(new { appointmentId = new { type = "string", format = "uuid" } }, "appointmentId"), true),
        new("GetPracticeInformation", "Gibt Öffnungszeiten und Praxisinformationen zurück.", Schema(new { }, ""))
    ];

    public async Task<ChatResponse> ProcessAsync(ChatRequest request, string actor, CancellationToken ct)
    {
        var requestId = request.RequestId ?? Guid.NewGuid().ToString("N");
        var startedAt = Stopwatch.GetTimestamp();
        Guid? conversationId = null;
        Guid workflowId = Guid.Empty;
        if (conversations is not null)
        {
            var begun = await conversations.BeginExecutionAsync(actor, request.ConversationId, requestId, request.Message, ct);
            conversationId = begun.Summary.Id;
            workflowId = begun.Workflow.Id;
            if (begun.Existing)
                return new(begun.Workflow.AssistantResponse ?? "Die Anfrage wird noch verarbeitet.", [], ConversationId: conversationId);
        }
        var events = new List<WorkflowEventDto> { Event("User message received", "completed", "German request") };
        var messages = new List<AIMessage> { new("system", "Du bist die sichere KI-Rezeption von PraxisFlow. Nutze ausschließlich die bereitgestellten Tools. Erfinde niemals Patienten, Termine oder Erfolge. Schreibe auf Deutsch.") };
        if (conversations is not null && conversationId.HasValue)
        {
            var history = await conversations.GetAsync(conversationId.Value, actor, ct);
            if (history is not null) messages.AddRange(history.Messages.Where(message => message.Role is "user" or "assistant").Select(message => new AIMessage(message.Role, message.Content)));
        }
        else messages.Add(new("user", request.Message));
        AppointmentDto? createdAppointment = null;
        var executedSideEffects = new HashSet<string>(StringComparer.Ordinal);
        var toolRecords = new List<WorkflowToolExecutionInput>();

        async Task<ChatResponse> FinishAsync(string reply, string status, string? error = null)
        {
            if (conversations is not null && conversationId.HasValue)
                await conversations.AppendAssistantResultAsync(conversationId.Value, workflowId, reply, events, toolRecords, status, error, (int)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds, ct);
            return new(reply, events, createdAppointment, conversationId);
        }

        for (var iteration = 1; iteration <= MaxIterations; iteration++)
        {
            ct.ThrowIfCancellationRequested();
            var stopwatch = Stopwatch.StartNew();
            AIProviderResponse response;
            try { response = await provider.CompleteAsync(messages, Tools, ct); }
            catch (AIProviderException exception) { events.Add(Event("LLM request", "failed", exception.Message, stopwatch.ElapsedMilliseconds)); return await FinishAsync("Der KI-Dienst ist momentan nicht verfügbar. Bitte versuchen Sie es später erneut.", "Failed", exception.Message); }
            stopwatch.Stop();
            events.Add(Event("LLM response", "completed", response.ToolCalls.Count == 0 ? "final response" : $"{response.ToolCalls.Count} tool call(s)", stopwatch.ElapsedMilliseconds));
            if (response.ToolCalls.Count == 0)
            {
                events.Add(Event("Final assistant response", "completed", "response generated"));
                return await FinishAsync(response.Text ?? "Ich konnte keine Antwort erzeugen.", "Completed");
            }

            messages.Add(new("assistant", response.Text, ToolCalls: response.ToolCalls));

            foreach (var call in response.ToolCalls)
            {
                events.Add(Event("Tool selected", "completed", call.Name, 0, SummarizeArguments(call.Arguments)));
                var definition = Tools.FirstOrDefault(tool => tool.Name == call.Name);
                if (definition is null) { events.Add(Event("Tool validation", "failed", "Unbekanntes Tool.")); return await FinishAsync("Die KI hat ein nicht freigegebenes Werkzeug angefordert.", "Failed", "Unbekanntes Tool."); }
                try { ValidateArguments(call.Name, call.Arguments); }
                catch (JsonException exception) { events.Add(Event("Tool validation", "failed", exception.Message)); return await FinishAsync("Die KI hat ungültige Tool-Argumente angefordert.", "Failed", exception.Message); }
                if (definition.RequiresConfirmation && !request.Confirmed)
                {
                    events.Add(Event("Confirmation required", "waiting", call.Name, 0, SummarizeArguments(call.Arguments)));
                    return new($"Die Aktion „{call.Name}“ verändert Daten. Bitte bestätigen Sie die vorgeschlagene Aktion ausdrücklich.", events);
                }

                var toolTimer = Stopwatch.StartNew();
                try
                {
                    var sideEffectKey = definition.RequiresConfirmation ? $"{call.Name}:{call.Arguments.GetRawText()}" : null;
                    if (sideEffectKey is not null && !executedSideEffects.Add(sideEffectKey))
                    {
                        events.Add(Event("Tool execution result", "skipped", "Duplicate side effect prevented.", 0, call.Name));
                        messages.Add(new("tool", JsonSerializer.Serialize(new { success = false, error = "duplicate_side_effect_prevented" }), call.Id, call.Name));
                        toolRecords.Add(new(call.Id, call.Name, PersistableArguments(call.Name, call.Arguments), null, "Skipped", "duplicate_side_effect_prevented", 0));
                        continue;
                    }
                    var result = await ExecuteToolAsync(call, actor, ct);
                    toolTimer.Stop();
                    events.Add(Event("Tool execution result", "completed", call.Name, toolTimer.ElapsedMilliseconds, SummarizeResult(result)));
                    if (result.CreatedAppointment is not null) createdAppointment = result.CreatedAppointment;
                    var resultJson = JsonSerializer.Serialize(result.Value);
                    messages.Add(new("tool", resultJson, call.Id, call.Name));
                    toolRecords.Add(new(call.Id, call.Name, PersistableArguments(call.Name, call.Arguments), PersistableResultJson(call.Name, result.Value), "Completed", null, (int)Math.Min(toolTimer.ElapsedMilliseconds, int.MaxValue)));
                }
                catch (Exception exception) when (exception is DomainException or KeyNotFoundException or ValidationException or JsonException or FormatException)
                { toolTimer.Stop(); events.Add(Event("Tool execution result", "failed", exception.Message, toolTimer.ElapsedMilliseconds)); var errorJson = JsonSerializer.Serialize(new { success = false, error = exception.Message }); messages.Add(new("tool", errorJson, call.Id, call.Name)); toolRecords.Add(new(call.Id, call.Name, PersistableArguments(call.Name, call.Arguments), JsonSerializer.Serialize(new { success = false }), "Failed", exception.Message, (int)Math.Min(toolTimer.ElapsedMilliseconds, int.MaxValue))); }
            }
        }

        events.Add(Event("Iteration limit", "failed", $"Maximum of {MaxIterations} tool iterations reached."));
        return await FinishAsync("Die KI-Ausführung wurde aus Sicherheitsgründen beendet. Bitte formulieren Sie Ihre Anfrage neu.", "Failed", "Maximum tool iterations reached.");
    }

    private async Task<ToolExecution> ExecuteToolAsync(AIToolCall call, string actor, CancellationToken ct)
    {
        var args = call.Arguments;
        switch (call.Name)
        {
            case "SearchAvailableAppointments": return new(true, await practice.SearchAvailableAppointmentsAsync(args.GetDateTime("fromUtc"), args.GetDateTime("toUtc"), args.TryGetString("doctorName"), ct), null);
            case "FindPatient": return new(true, await practice.FindPatientAsync(args.GetRequiredString("search"), ct), null);
            case "CreatePatient": return new(true, await practice.CreatePatientAsync(new(args.GetRequiredString("firstName"), args.GetRequiredString("lastName"), args.GetDateOnly("birthDate"), args.GetRequiredString("email"), args.GetRequiredString("phone")), actor, ct), null);
            case "CreateAppointment": return await CreateAppointmentAsync(args, actor, ct);
            case "RescheduleAppointment": return await RescheduleAsync(args, actor, ct);
            case "CancelAppointment": return await CancelAsync(args, actor, ct);
            case "GetPracticeInformation": return new(true, practice.GetPracticeInformation(), null);
            default: throw new JsonException("Unbekanntes Tool.");
        }
    }

    private async Task<ToolExecution> CreateAppointmentAsync(JsonElement args, string actor, CancellationToken ct)
    {
        var result = await practice.CreateAppointmentAsync(new(Guid.Parse(args.GetRequiredString("patientId")), args.GetRequiredString("doctorName"), args.GetDateTime("startsAtUtc"), args.GetDateTime("endsAtUtc"), args.GetRequiredString("reason"), true), actor, ct);
        return new(true, result, result);
    }
    private async Task<ToolExecution> RescheduleAsync(JsonElement args, string actor, CancellationToken ct) => new(true, await practice.RescheduleAppointmentAsync(Guid.Parse(args.GetRequiredString("appointmentId")), new(args.GetDateTime("startsAtUtc"), args.GetDateTime("endsAtUtc"), true), actor, ct), null);
    private async Task<ToolExecution> CancelAsync(JsonElement args, string actor, CancellationToken ct) { await practice.CancelAppointmentAsync(Guid.Parse(args.GetRequiredString("appointmentId")), true, actor, ct); return new(true, new { success = true, appointmentId = args.GetRequiredString("appointmentId") }, null); }

    private static object Schema(object properties, params string[] required) => new { type = "object", properties, required = required.Where(value => value.Length > 0).ToArray(), additionalProperties = false };
    private static WorkflowEventDto Event(string step, string status, string detail, long durationMs = 0, string? payload = null) => new(DateTime.UtcNow, step, status, detail, (int)Math.Min(durationMs, int.MaxValue), payload);
    private static string SummarizeArguments(JsonElement args) => string.Join(", ", args.EnumerateObject().Select(property => property.Name));
    private static string SummarizeResult(ToolExecution result) => result.CreatedAppointment is not null ? "appointment created" : result.Value is null ? "no match" : "structured result returned";
    private static string PersistableArguments(string name, JsonElement arguments)
    {
        var node = JsonNode.Parse(arguments.GetRawText())!.AsObject();
        if (name is "FindPatient") node["search"] = "[redacted]";
        if (name is "CreatePatient") foreach (var field in new[] { "firstName", "lastName", "email", "phone" }) if (node.ContainsKey(field)) node[field] = "[redacted]";
        if (name is "CreateAppointment" && node.ContainsKey("reason")) node["reason"] = "[redacted]";
        return node.ToJsonString();
    }
    private static string PersistableResultJson(string name, object? value)
        => name is "FindPatient" ? JsonSerializer.Serialize(new { found = value is not null }) : name is "CreatePatient" or "CreateAppointment" ? JsonSerializer.Serialize(new { success = value is not null }) : JsonSerializer.Serialize(value);
    private static void ValidateArguments(string name, JsonElement arguments)
    {
        var allowed = name switch
        {
            "SearchAvailableAppointments" => new[] { "fromUtc", "toUtc", "doctorName" },
            "FindPatient" => new[] { "search" },
            "CreatePatient" => new[] { "firstName", "lastName", "birthDate", "email", "phone" },
            "CreateAppointment" => new[] { "patientId", "doctorName", "startsAtUtc", "endsAtUtc", "reason" },
            "RescheduleAppointment" => new[] { "appointmentId", "startsAtUtc", "endsAtUtc" },
            "CancelAppointment" => new[] { "appointmentId" },
            "GetPracticeInformation" => Array.Empty<string>(),
            _ => throw new JsonException("Unbekanntes Tool.")
        };
        if (arguments.ValueKind != JsonValueKind.Object || arguments.EnumerateObject().Any(property => !allowed.Contains(property.Name, StringComparer.Ordinal))) throw new JsonException("Tool arguments enthalten nicht erlaubte Felder.");
        foreach (var required in allowed.Where(field => name is "SearchAvailableAppointments" && field is "fromUtc" or "toUtc" || name is "FindPatient" or "CreatePatient" or "CreateAppointment" or "RescheduleAppointment" or "CancelAppointment")) _ = arguments.GetProperty(required);
    }
}

public sealed record ToolExecution(bool Success, object? Value, AppointmentDto? CreatedAppointment);

internal static class JsonElementExtensions
{
    public static string GetRequiredString(this JsonElement element, string name) => element.GetProperty(name).GetString() is { Length: > 0 } value ? value : throw new JsonException($"Argument '{name}' is required.");
    public static string? TryGetString(this JsonElement element, string name) => element.TryGetProperty(name, out var value) ? value.GetString() : null;
    public static DateTime GetDateTime(this JsonElement element, string name) => element.GetProperty(name).GetDateTime();
    public static DateOnly GetDateOnly(this JsonElement element, string name) => DateOnly.Parse(element.GetRequiredString(name));
}
