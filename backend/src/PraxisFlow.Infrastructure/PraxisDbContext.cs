using Microsoft.EntityFrameworkCore;
using PraxisFlow.Application;
using PraxisFlow.Domain;

namespace PraxisFlow.Infrastructure;

public sealed class PraxisDbContext(DbContextOptions<PraxisDbContext> options) : DbContext(options), IPracticeDb
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<ActivityLog> Activities => Set<ActivityLog>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Patient>(e => { e.HasKey(x => x.Id); e.Property(x => x.FirstName).HasMaxLength(80).IsRequired(); e.Property(x => x.LastName).HasMaxLength(80).IsRequired(); e.Property(x => x.Email).HasMaxLength(200).IsRequired(); e.HasIndex(x => new { x.LastName, x.FirstName }); });
        b.Entity<Appointment>(e => { e.HasKey(x => x.Id); e.Property(x => x.DoctorName).HasMaxLength(120).IsRequired(); e.Property(x => x.Reason).HasMaxLength(240).IsRequired(); e.HasOne(x => x.Patient).WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x => new { x.DoctorName, x.StartsAtUtc, x.Status }); });
        b.Entity<ActivityLog>(e => { e.HasKey(x => x.Id); e.Property(x => x.Operation).HasMaxLength(100).IsRequired(); e.HasIndex(x => x.OccurredAtUtc); });
    }
}
