using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PraxisFlow.Application;

namespace PraxisFlow.Infrastructure;

public sealed class MockAIProvider : IAIProvider
{
    public Task<AIProviderResponse> CompleteAsync(string message, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct)
    {
        if (!message.Contains("termin", StringComparison.OrdinalIgnoreCase) && !message.Contains("verfügbar", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(new AIProviderResponse("Ich kann Verfügbarkeiten prüfen und bestätigte Termine anlegen.", null));
        var monday = DateTime.UtcNow.Date.AddDays(1); while (monday.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) monday = monday.AddDays(1);
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(new { fromUtc = monday.AddHours(8), toUtc = monday.AddHours(18) }));
        return Task.FromResult(new AIProviderResponse(null, new AIToolCall("SearchAvailableAppointments", doc.RootElement.Clone())));
    }
}

public sealed class OpenAICompatibleProvider(HttpClient http, IConfiguration config) : IAIProvider
{
    public async Task<AIProviderResponse> CompleteAsync(string message, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct)
    {
        var endpoint = config["AI:Endpoint"] ?? throw new InvalidOperationException("AI:Endpoint ist nicht konfiguriert."); var model = config["AI:Model"] ?? throw new InvalidOperationException("AI:Model ist nicht konfiguriert.");
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint); request.Headers.Authorization = new("Bearer", config["AI:ApiKey"] ?? throw new InvalidOperationException("AI:ApiKey ist nicht konfiguriert.")); request.Content = JsonContent.Create(new { model, messages = new[] { new { role = "user", content = message } }, tools = tools.Select(t => new { type = "function", function = new { name = t.Name, description = t.Description, parameters = t.Parameters } }) });
        using var response = await http.SendAsync(request, ct); response.EnsureSuccessStatusCode(); var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct); var choice = body.GetProperty("choices")[0].GetProperty("message");
        if (choice.TryGetProperty("tool_calls", out var calls) && calls.GetArrayLength() > 0) { var function = calls[0].GetProperty("function"); using var args = JsonDocument.Parse(function.GetProperty("arguments").GetString()!); return new(null, new AIToolCall(function.GetProperty("name").GetString()!, args.RootElement.Clone())); }
        return new(choice.TryGetProperty("content", out var content) ? content.GetString() : "", null);
    }
}
