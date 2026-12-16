using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;
[ApiController, Authorize, Route("api")]
public sealed class PracticeController(IPracticeService service) : ControllerBase
{
    [HttpGet("dashboard")] public Task<DashboardDto> Dashboard(CancellationToken ct) => service.GetDashboardAsync(ct);
    [HttpGet("patients")] public Task<IReadOnlyList<PatientDto>> Patients([FromQuery] string? search, CancellationToken ct) => service.SearchPatientsAsync(search, ct);
    [HttpPost("patients")] public async Task<IActionResult> CreatePatient(CreatePatientCommand c, CancellationToken ct) => Ok(await service.CreatePatientAsync(c, User.Identity?.Name ?? "user", ct));
    [HttpGet("appointments")] public Task<IReadOnlyList<AppointmentDto>> Appointments([FromQuery] DateOnly? date, CancellationToken ct) => service.GetAppointmentsAsync(date, ct);
    [HttpPost("appointments")] public async Task<IActionResult> CreateAppointment(CreateAppointmentCommand c, CancellationToken ct) => Ok(await service.CreateAppointmentAsync(c, User.Identity?.Name ?? "user", ct));
    [HttpGet("activity")] public Task<IReadOnlyList<WorkflowEventDto>> Activity(CancellationToken ct) => service.GetActivityAsync(ct);
}
