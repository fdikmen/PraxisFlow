namespace PraxisFlow.Domain;

public enum AppointmentStatus { Scheduled, Completed, Cancelled }
public enum UserRole { Admin, Doctor, Receptionist }

public sealed class Patient
{
    private Patient() { }
    public Patient(string firstName, string lastName, DateOnly birthDate, string email, string phone)
    { Id = Guid.NewGuid(); FirstName = firstName; LastName = lastName; BirthDate = birthDate; Email = email; Phone = phone; CreatedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public DateOnly BirthDate { get; private set; }
    public string Email { get; private set; } = "";
    public string Phone { get; private set; } = "";
    public DateTime CreatedAtUtc { get; private set; }
    public void Update(string firstName, string lastName, string email, string phone) { FirstName = firstName; LastName = lastName; Email = email; Phone = phone; }
}

public sealed class Appointment
{
    private Appointment() { }
    public Appointment(Guid patientId, string doctorName, DateTime startsAtUtc, DateTime endsAtUtc, string reason)
    { if (endsAtUtc <= startsAtUtc) throw new DomainException("Das Ende muss nach dem Beginn liegen."); Id = Guid.NewGuid(); PatientId = patientId; DoctorName = doctorName; StartsAtUtc = startsAtUtc; EndsAtUtc = endsAtUtc; Reason = reason; Status = AppointmentStatus.Scheduled; CreatedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Patient? Patient { get; private set; }
    public string DoctorName { get; private set; } = "";
    public DateTime StartsAtUtc { get; private set; }
    public DateTime EndsAtUtc { get; private set; }
    public string Reason { get; private set; } = "";
    public AppointmentStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public void Reschedule(DateTime start, DateTime end) { if (end <= start) throw new DomainException("Das Ende muss nach dem Beginn liegen."); StartsAtUtc = start; EndsAtUtc = end; }
    public void Cancel() => Status = AppointmentStatus.Cancelled;
}

public sealed class ActivityLog
{
    private ActivityLog() { }
    public ActivityLog(string actor, string operation, string? metadata = null) { Id = Guid.NewGuid(); Actor = actor; Operation = operation; Metadata = metadata; OccurredAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public string Actor { get; private set; } = "";
    public string Operation { get; private set; } = "";
    public string? Metadata { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
}

public sealed class DomainException(string message) : Exception(message);
