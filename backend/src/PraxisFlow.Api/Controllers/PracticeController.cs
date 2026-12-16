using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;
[ApiController, Authorize, Route("api")]
public sealed class PracticeController(IPracticeService service, IHubContext<UpdatesHub> hub, ILogger<PracticeController> logger) : ControllerBase
{
    [HttpGet("dashboard")] public Task<DashboardDto> Dashboard(CancellationToken ct) => service.GetDashboardAsync(ct);
    [HttpGet("patients")] public Task<IReadOnlyList<PatientDto>> Patients([FromQuery] string? search, CancellationToken ct) => service.SearchPatientsAsync(search, ct);
    [HttpPost("patients")] public async Task<IActionResult> CreatePatient(CreatePatientCommand c, CancellationToken ct) => Ok(await service.CreatePatientAsync(c, User.Identity?.Name ?? "user", ct));
    [HttpGet("appointments")] public Task<IReadOnlyList<AppointmentDto>> Appointments([FromQuery] DateOnly? date, CancellationToken ct) => service.GetAppointmentsAsync(date, ct);
    [HttpPost("appointments")] public async Task<IActionResult> CreateAppointment(CreateAppointmentCommand c, CancellationToken ct) { var result = await service.CreateAppointmentAsync(c, User.Identity?.Name ?? "user", ct); await BroadcastAsync(new { type = "created", appointment = result }); return Ok(result); }
    [HttpPost("appointments/{id:guid}/reschedule")] public async Task<AppointmentDto> Reschedule(Guid id, RescheduleAppointmentCommand c, CancellationToken ct) { var result = await service.RescheduleAppointmentAsync(id, c, User.Identity?.Name ?? "user", ct); await BroadcastAsync(new { type = "rescheduled", appointment = result }); return result; }
    [HttpPost("appointments/{id:guid}/cancel")] public async Task<IActionResult> Cancel(Guid id, [FromBody] ConfirmationRequest c, CancellationToken ct) { await service.CancelAppointmentAsync(id, c.Confirmed, User.Identity?.Name ?? "user", ct); await BroadcastAsync(new { type = "cancelled", appointmentId = id }); return NoContent(); }
    [HttpGet("appointments/available")] public Task<IReadOnlyList<AppointmentDto>> Available([FromQuery] DateTime fromUtc, [FromQuery] DateTime toUtc, [FromQuery] string? doctorName, CancellationToken ct) => service.SearchAvailableAppointmentsAsync(fromUtc, toUtc, doctorName, ct);
    [HttpGet("activity")] public Task<IReadOnlyList<WorkflowEventDto>> Activity(CancellationToken ct) => service.GetActivityAsync(ct);

    private async Task BroadcastAsync(object message)
    {
        // Persistence already succeeded; a disconnected dashboard must not turn a successful booking into HTTP 500.
        try { await hub.Clients.All.SendAsync("appointmentChanged", message, CancellationToken.None); }
        catch (Exception exception) { logger.LogWarning(exception, "SignalR appointment broadcast failed after persistence."); }
    }
}
public sealed record ConfirmationRequest(bool Confirmed);
