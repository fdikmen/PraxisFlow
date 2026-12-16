using PraxisFlow.Domain;

namespace PraxisFlow.Application.Tests;
public sealed class DomainRulesTests
{
    [Fact]
    public void Appointment_rejects_an_end_before_start()
    {
        var patient = new Patient("Test", "Patient", new DateOnly(1990, 1, 1), "test@example.test", "+49 1");
        Assert.Throws<DomainException>(() => new Appointment(patient.Id, "Dr. Test", DateTime.UtcNow, DateTime.UtcNow.AddMinutes(-1), "Kontrolle"));
    }

    [Fact]
    public void Cancel_changes_status_to_cancelled()
    {
        var patient = new Patient("Test", "Patient", new DateOnly(1990, 1, 1), "test@example.test", "+49 1");
        var appointment = new Appointment(patient.Id, "Dr. Test", DateTime.UtcNow, DateTime.UtcNow.AddMinutes(30), "Kontrolle");
        appointment.Cancel();
        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
    }
}
