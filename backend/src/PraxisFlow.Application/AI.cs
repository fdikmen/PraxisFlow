using System.Text.Json;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public sealed record AIToolCall(string Name, JsonElement Arguments);
public sealed record AIProviderResponse(string? Text, AIToolCall? ToolCall);
public interface IAIProvider
{
    Task<AIProviderResponse> CompleteAsync(string message, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct);
}
public sealed record AIToolDefinition(string Name, string Description, object Parameters);
public interface IAIAssistantService
{
    Task<ChatResponse> ProcessAsync(ChatRequest request, string actor, CancellationToken ct);
}

public sealed class AIAssistantService(IAIProvider provider, IPracticeService practice) : IAIAssistantService
{
    private static readonly IReadOnlyList<AIToolDefinition> Tools =
    [
        new("SearchAvailableAppointments", "Sucht bestehende Termine in einem Zeitraum.", new { type = "object", properties = new { fromUtc = new { type = "string" }, toUtc = new { type = "string" }, doctorName = new { type = "string" } }, required = new[] { "fromUtc", "toUtc" } }),
        new("CreateAppointment", "Legt nach ausdrücklicher Bestätigung einen Termin an.", new { type = "object", properties = new { patientId = new { type = "string" }, startsAtUtc = new { type = "string" }, endsAtUtc = new { type = "string" }, doctorName = new { type = "string" }, reason = new { type = "string" } }, required = new[] { "patientId", "startsAtUtc", "endsAtUtc", "doctorName", "reason" } })
    ];

    public async Task<ChatResponse> ProcessAsync(ChatRequest request, string actor, CancellationToken ct)
    {
        var events = new List<WorkflowEventDto> { Event("User message received", "completed", "German request") };
        var response = await provider.CompleteAsync(request.Message, Tools, ct);
        events.Add(Event("Intent interpreted", "completed", response.ToolCall?.Name ?? "natural-language response"));
        if (response.ToolCall is null) return new(response.Text ?? "Bitte nennen Sie Ihren Terminwunsch.", events);
        events.Add(Event("Tool selected", "completed", response.ToolCall.Name));
        try
        {
            if (response.ToolCall.Name == "SearchAvailableAppointments")
            {
                var args = response.ToolCall.Arguments; var from = args.GetProperty("fromUtc").GetDateTime(); var to = args.GetProperty("toUtc").GetDateTime(); var doctor = args.TryGetProperty("doctorName", out var d) ? d.GetString() : null;
                var results = await practice.SearchAvailableAppointmentsAsync(from, to, doctor, ct); events.Add(Event("Backend validation and PostgreSQL query", "completed", $"{results.Count} records"));
                return new(results.Count == 0 ? "Im angefragten Zeitraum wurden keine Termine gefunden." : $"Ich habe {results.Count} Termin(e) im System gefunden. Bitte wählen Sie einen Zeitraum und bestätigen Sie die Buchung.", events);
            }
            if (response.ToolCall.Name == "CreateAppointment")
            {
                if (!request.Confirmed) return new("Die Buchung würde einen Termin anlegen. Bitte bestätigen Sie die gewünschte Buchung ausdrücklich.", events);
                var args = response.ToolCall.Arguments; var created = await practice.CreateAppointmentAsync(new(Guid.Parse(args.GetProperty("patientId").GetString()!), args.GetProperty("doctorName").GetString()!, args.GetProperty("startsAtUtc").GetDateTime(), args.GetProperty("endsAtUtc").GetDateTime(), args.GetProperty("reason").GetString()!, true), actor, ct); events.Add(Event("Application use case and PostgreSQL operation", "completed", "appointment created")); return new("Der Termin wurde erfolgreich angelegt.", events, created);
            }
            return new("Dieses Werkzeug ist für die aktuelle Demo nicht freigeschaltet.", events);
        }
        catch (Exception ex) when (ex is DomainException or KeyNotFoundException)
        { events.Add(Event("Backend validation", "failed", ex.Message)); return new($"Die Aktion konnte nicht ausgeführt werden: {ex.Message}", events); }
    }
    private static WorkflowEventDto Event(string step, string status, string detail) => new(DateTime.UtcNow, step, status, detail);
}
