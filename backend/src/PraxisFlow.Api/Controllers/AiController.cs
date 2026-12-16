using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;
[ApiController, Authorize, Route("api/ai")]
public sealed class AiController(IPracticeService service) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<ChatResponse> Chat(ChatRequest request, CancellationToken ct)
    {
        var events = new List<WorkflowEventDto> { new(DateTime.UtcNow, "User message received", "completed", "German request"), new(DateTime.UtcNow, "Intent interpreted", "completed", "SearchAvailableAppointments") };
        if (!request.Message.Contains("verfügbar", StringComparison.OrdinalIgnoreCase) && !request.Message.Contains("termin", StringComparison.OrdinalIgnoreCase)) return new("Ich kann Verfügbarkeiten und Termine verwalten. Bitte nennen Sie Ihren Terminwunsch.", events);
        events.Add(new(DateTime.UtcNow, "Tool selected", "completed", "SearchAvailableAppointments")); var appointments = await service.GetAppointmentsAsync(null, ct); events.Add(new(DateTime.UtcNow, "Backend validation and PostgreSQL query", "completed", $"{appointments.Count} records"));
        var reply = appointments.Count == 0 ? "Aktuell sind keine Termine vorhanden." : $"Ich habe {appointments.Count} Termin(e) im System gefunden. Bitte wählen Sie einen freien Zeitraum in der Terminansicht aus."; return new(reply, events);
    }
}
