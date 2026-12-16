using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PraxisFlow.Application;

namespace PraxisFlow.Infrastructure;

public sealed class MockAIProvider : IAIProvider
{
    public Task<AIProviderResponse> CompleteAsync(IReadOnlyList<AIMessage> messages, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct)
    {
        var latest = messages.LastOrDefault(message => message.Role == "user")?.Content ?? string.Empty;
        if (messages.Any(message => message.Role == "tool")) return Task.FromResult(new AIProviderResponse("Die Tool-Ausführung wurde abgeschlossen. Bitte prüfen Sie das Ergebnis im Workflow.", []));
        if (latest.Contains("praxis", StringComparison.OrdinalIgnoreCase) || latest.Contains("öffnungs", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(new AIProviderResponse(null, [new("mock-practice", "GetPracticeInformation", JsonSerializer.SerializeToElement(new { }))]));
        if (latest.Contains("patient", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(new AIProviderResponse(null, [new("mock-patient", "FindPatient", JsonSerializer.SerializeToElement(new { search = "Anna" }))]));
        if (latest.Contains("termin", StringComparison.OrdinalIgnoreCase) || latest.Contains("verfügbar", StringComparison.OrdinalIgnoreCase))
        {
            var monday = DateTime.UtcNow.Date.AddDays(1); while (monday.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) monday = monday.AddDays(1);
            return Task.FromResult(new AIProviderResponse(null, [new("mock-availability", "SearchAvailableAppointments", JsonSerializer.SerializeToElement(new { fromUtc = monday.AddHours(8), toUtc = monday.AddHours(18) }))]));
        }
        return Task.FromResult(new AIProviderResponse("Ich kann Termine, Patienten und Praxisinformationen verwalten.", []));
    }
}

public sealed class OpenAICompatibleProvider(HttpClient http, IConfiguration config) : IAIProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<AIProviderResponse> CompleteAsync(IReadOnlyList<AIMessage> messages, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct)
    {
        var endpoint = config["AI:Endpoint"] ?? throw new AIProviderException("AI:Endpoint ist nicht konfiguriert.");
        var model = config["AI:Model"] ?? throw new AIProviderException("AI:Model ist nicht konfiguriert.");
        var apiKey = config["AI:ApiKey"] ?? throw new AIProviderException("AI:ApiKey ist nicht konfiguriert.");
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            model,
            messages = messages.Select(message => message.Role == "tool"
                ? (object)new { role = "tool", content = message.Content, tool_call_id = message.ToolCallId, name = message.ToolName }
                : message.ToolCalls is { Count: > 0 }
                    ? (object)new { role = "assistant", content = message.Content, tool_calls = message.ToolCalls.Select(call => new { id = call.Id, type = "function", function = new { name = call.Name, arguments = call.Arguments.GetRawText() } }).ToArray() }
                    : new { role = message.Role, content = message.Content }).ToArray(),
            tools = tools.Select(tool => new { type = "function", function = new { name = tool.Name, description = tool.Description, parameters = tool.Parameters } }).ToArray(),
            tool_choice = "auto"
        }, options: JsonOptions);
        HttpResponseMessage response;
        try { response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new AIProviderException("Der KI-Dienst hat das Zeitlimit überschritten."); }
        catch (HttpRequestException exception) { throw new AIProviderException("Der KI-Dienst konnte nicht erreicht werden.", exception); }
        using (response)
        {
            var bodyText = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode) throw new AIProviderException($"Der KI-Dienst antwortete mit HTTP {(int)response.StatusCode}.");
            try
            {
                using var body = JsonDocument.Parse(bodyText);
                var message = body.RootElement.GetProperty("choices")[0].GetProperty("message");
                var text = message.TryGetProperty("content", out var content) && content.ValueKind != JsonValueKind.Null ? content.GetString() : null;
                var calls = new List<AIToolCall>();
                if (message.TryGetProperty("tool_calls", out var toolCalls))
                    foreach (var toolCall in toolCalls.EnumerateArray())
                    {
                        var function = toolCall.GetProperty("function");
                        using var arguments = JsonDocument.Parse(function.GetProperty("arguments").GetString() ?? throw new JsonException("Tool arguments fehlen."));
                        calls.Add(new(toolCall.GetProperty("id").GetString() ?? Guid.NewGuid().ToString("N"), function.GetProperty("name").GetString() ?? throw new JsonException("Tool name fehlt."), arguments.RootElement.Clone()));
                    }
                return new AIProviderResponse(text, calls);
            }
            catch (Exception exception) when (exception is JsonException or IndexOutOfRangeException or KeyNotFoundException)
            { throw new AIProviderException("Die Antwort des KI-Dienstes hatte ein ungültiges Format.", exception); }
        }
    }
}
