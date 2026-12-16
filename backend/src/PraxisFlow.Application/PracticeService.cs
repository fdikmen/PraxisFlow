using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public interface IPracticeDb
{
    DbSet<Patient> Patients { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<ActivityLog> Activities { get; }
    DbSet<Conversation> Conversations { get; }
    DbSet<ConversationMessage> ConversationMessages { get; }
    DbSet<AIWorkflowExecution> AIWorkflowExecutions { get; }
    DbSet<AIWorkflowToolExecution> AIWorkflowToolExecutions { get; }
    DbSet<Integration> Integrations { get; }
    DbSet<IntegrationExecution> IntegrationExecutions { get; }
    DbSet<IntegrationWebhookEvent> IntegrationWebhookEvents { get; }
    Task<int> SaveChangesAsync(CancellationToken ct);
}

public sealed class PracticeService(IPracticeDb db, IValidator<CreatePatientCommand> patientValidator, IValidator<CreateAppointmentCommand> appointmentValidator) : IPracticeService
{
    private static readonly TimeZoneInfo PracticeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
    public async Task<IReadOnlyList<PatientDto>> SearchPatientsAsync(string? search, CancellationToken ct) => await db.Patients.AsNoTracking().Where(p => string.IsNullOrWhiteSpace(search) || (p.FirstName + " " + p.LastName).ToLower().Contains(search!.ToLower())).OrderBy(p => p.LastName).Take(100).Select(p => new PatientDto(p.Id, p.FirstName, p.LastName, p.BirthDate, p.Email, p.Phone)).ToListAsync(ct);
    public async Task<PatientDto?> FindPatientAsync(string search, CancellationToken ct) => await db.Patients.AsNoTracking().Where(p => (p.FirstName + " " + p.LastName).ToLower().Contains(search.ToLower())).OrderBy(p => p.LastName).Select(p => new PatientDto(p.Id, p.FirstName, p.LastName, p.BirthDate, p.Email, p.Phone)).FirstOrDefaultAsync(ct);
    public async Task<PatientDto> CreatePatientAsync(CreatePatientCommand command, string actor, CancellationToken ct)
    { await patientValidator.ValidateAndThrowAsync(command, ct); var p = new Patient(command.FirstName, command.LastName, command.BirthDate, command.Email, command.Phone); db.Patients.Add(p); db.Activities.Add(new ActivityLog(actor, "PatientCreated", "synthetic patient record")); await db.SaveChangesAsync(ct); return new(p.Id, p.FirstName, p.LastName, p.BirthDate, p.Email, p.Phone); }
    public async Task<IReadOnlyList<AppointmentDto>> GetAppointmentsAsync(DateOnly? date, CancellationToken ct)
    { var q = db.Appointments.AsNoTracking().Include(a => a.Patient).Where(a => a.Status != AppointmentStatus.Cancelled); if (date.HasValue) { var start = date.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc); var end = start.AddDays(1); q = q.Where(a => a.StartsAtUtc >= start && a.StartsAtUtc < end); } return await q.OrderBy(a => a.StartsAtUtc).Select(ToDto()).ToListAsync(ct); }
    // Stored instants stay in UTC; business-hour validation is performed in the practice timezone.
    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentCommand command, string actor, CancellationToken ct)
    { await appointmentValidator.ValidateAndThrowAsync(command, ct); if (!command.Confirmed) throw new DomainException("Bestätigung erforderlich."); if (command.StartsAtUtc < DateTime.UtcNow.AddMinutes(-1)) throw new DomainException("Termine müssen in der Zukunft liegen."); var localStart = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(command.StartsAtUtc, DateTimeKind.Utc), PracticeTimeZone); var localEnd = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(command.EndsAtUtc, DateTimeKind.Utc), PracticeTimeZone); if (localStart.TimeOfDay < TimeSpan.FromHours(8) || localEnd.TimeOfDay > TimeSpan.FromHours(18)) throw new DomainException("Die Praxis ist zwischen 08:00 und 18:00 Uhr geöffnet."); if (!await db.Patients.AnyAsync(p => p.Id == command.PatientId, ct)) throw new KeyNotFoundException("Patient nicht gefunden."); var conflict = await db.Appointments.AnyAsync(a => a.Status != AppointmentStatus.Cancelled && a.DoctorName == command.DoctorName && a.StartsAtUtc < command.EndsAtUtc && command.StartsAtUtc < a.EndsAtUtc, ct); if (conflict) throw new DomainException("Dieser Zeitraum ist bereits vergeben."); var a = new Appointment(command.PatientId, command.DoctorName, command.StartsAtUtc, command.EndsAtUtc, command.Reason); db.Appointments.Add(a); db.Activities.Add(new ActivityLog(actor, "AppointmentCreated", "appointment booking")); await db.SaveChangesAsync(ct); await db.Appointments.Entry(a).Reference(x => x.Patient).LoadAsync(ct); return Map(a); }
    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct) { var today = DateTime.UtcNow.Date; return new(await db.Patients.CountAsync(ct), await db.Appointments.CountAsync(a => a.StartsAtUtc >= today && a.StartsAtUtc < today.AddDays(1) && a.Status == AppointmentStatus.Scheduled, ct), await db.Appointments.CountAsync(a => a.StartsAtUtc >= DateTime.UtcNow && a.Status == AppointmentStatus.Scheduled, ct), await db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Cancelled, ct), await db.Appointments.AsNoTracking().Include(a => a.Patient).OrderByDescending(a => a.StartsAtUtc).Take(5).Select(ToDto()).ToListAsync(ct)); }
    public async Task<AppointmentDto> RescheduleAppointmentAsync(Guid appointmentId, RescheduleAppointmentCommand command, string actor, CancellationToken ct)
    { if (!command.Confirmed) throw new DomainException("Bestätigung erforderlich."); var a = await db.Appointments.Include(x => x.Patient).SingleOrDefaultAsync(x => x.Id == appointmentId, ct) ?? throw new KeyNotFoundException("Termin nicht gefunden."); if (a.Status == AppointmentStatus.Cancelled) throw new DomainException("Ein abgesagter Termin kann nicht verschoben werden."); var conflict = await db.Appointments.AnyAsync(x => x.Id != appointmentId && x.Status == AppointmentStatus.Scheduled && x.DoctorName == a.DoctorName && x.StartsAtUtc < command.EndsAtUtc && command.StartsAtUtc < x.EndsAtUtc, ct); if (conflict) throw new DomainException("Dieser Zeitraum ist bereits vergeben."); a.Reschedule(command.StartsAtUtc, command.EndsAtUtc); db.Activities.Add(new ActivityLog(actor, "AppointmentRescheduled", "appointment rescheduled")); await db.SaveChangesAsync(ct); return Map(a); }
    public async Task CancelAppointmentAsync(Guid appointmentId, bool confirmed, string actor, CancellationToken ct)
    { if (!confirmed) throw new DomainException("Bestätigung erforderlich."); var a = await db.Appointments.SingleOrDefaultAsync(x => x.Id == appointmentId, ct) ?? throw new KeyNotFoundException("Termin nicht gefunden."); a.Cancel(); db.Activities.Add(new ActivityLog(actor, "AppointmentCancelled", "appointment cancelled")); await db.SaveChangesAsync(ct); }
    public async Task<IReadOnlyList<AppointmentDto>> SearchAvailableAppointmentsAsync(DateTime fromUtc, DateTime toUtc, string? doctorName, CancellationToken ct)
    { var q = db.Appointments.AsNoTracking().Include(x => x.Patient).Where(x => x.Status == AppointmentStatus.Scheduled && x.StartsAtUtc >= fromUtc && x.EndsAtUtc <= toUtc); if (!string.IsNullOrWhiteSpace(doctorName)) q = q.Where(x => x.DoctorName == doctorName); return await q.OrderBy(x => x.StartsAtUtc).Select(ToDto()).ToListAsync(ct); }
    public async Task<IReadOnlyList<WorkflowEventDto>> GetActivityAsync(CancellationToken ct) => await db.Activities.AsNoTracking().OrderByDescending(x => x.OccurredAtUtc).Take(50).Select(x => new WorkflowEventDto(x.OccurredAtUtc, x.Operation, "completed", x.Metadata)).ToListAsync(ct);
    public PracticeInformationDto GetPracticeInformation() => new("Praxis am Stadtpark", "Berlin", "Europe/Berlin", "Montag bis Freitag, 08:00 bis 18:00 Uhr", "Synthetische Demo-Praxis für PraxisFlow.");
    private static System.Linq.Expressions.Expression<Func<Appointment, AppointmentDto>> ToDto() => a => new(a.Id, a.PatientId, a.Patient == null ? "Unbekannt" : a.Patient.FirstName + " " + a.Patient.LastName, a.DoctorName, a.StartsAtUtc, a.EndsAtUtc, a.Reason, a.Status);
    private static AppointmentDto Map(Appointment a) => new(a.Id, a.PatientId, a.Patient == null ? "Unbekannt" : a.Patient.FirstName + " " + a.Patient.LastName, a.DoctorName, a.StartsAtUtc, a.EndsAtUtc, a.Reason, a.Status);
}
