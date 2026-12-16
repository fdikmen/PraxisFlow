using Microsoft.EntityFrameworkCore;
using PraxisFlow.Application;
using PraxisFlow.Domain;

namespace PraxisFlow.Infrastructure;

public sealed class PraxisDbContext(DbContextOptions<PraxisDbContext> options) : DbContext(options), IPracticeDb
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<ActivityLog> Activities => Set<ActivityLog>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationMessage> ConversationMessages => Set<ConversationMessage>();
    public DbSet<AIWorkflowExecution> AIWorkflowExecutions => Set<AIWorkflowExecution>();
    public DbSet<AIWorkflowToolExecution> AIWorkflowToolExecutions => Set<AIWorkflowToolExecution>();
    public DbSet<Integration> Integrations => Set<Integration>();
    public DbSet<IntegrationExecution> IntegrationExecutions => Set<IntegrationExecution>();
    public DbSet<IntegrationWebhookEvent> IntegrationWebhookEvents => Set<IntegrationWebhookEvent>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Patient>(e => { e.HasKey(x => x.Id); e.Property(x => x.FirstName).HasMaxLength(80).IsRequired(); e.Property(x => x.LastName).HasMaxLength(80).IsRequired(); e.Property(x => x.Email).HasMaxLength(200).IsRequired(); e.HasIndex(x => new { x.LastName, x.FirstName }); });
        b.Entity<Appointment>(e => { e.HasKey(x => x.Id); e.Property(x => x.DoctorName).HasMaxLength(120).IsRequired(); e.Property(x => x.Reason).HasMaxLength(240).IsRequired(); e.HasOne(x => x.Patient).WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x => new { x.DoctorName, x.StartsAtUtc, x.Status }); });
        b.Entity<ActivityLog>(e => { e.HasKey(x => x.Id); e.Property(x => x.Operation).HasMaxLength(100).IsRequired(); e.HasIndex(x => x.OccurredAtUtc); });
        b.Entity<Conversation>(e => { e.HasKey(x => x.Id); e.Property(x => x.Owner).HasMaxLength(200).IsRequired(); e.HasIndex(x => new { x.Owner, x.UpdatedAtUtc }); });
        b.Entity<ConversationMessage>(e => { e.HasKey(x => x.Id); e.Property(x => x.Role).HasMaxLength(30).IsRequired(); e.Property(x => x.Content).HasMaxLength(20000); e.HasIndex(x => new { x.ConversationId, x.Sequence }).IsUnique(); e.HasOne<Conversation>().WithMany().HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade); });
        b.Entity<AIWorkflowExecution>(e => { e.HasKey(x => x.Id); e.Property(x => x.RequestId).HasMaxLength(100).IsRequired(); e.Property(x => x.UserMessage).HasMaxLength(20000).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasIndex(x => new { x.ConversationId, x.RequestId }).IsUnique(); e.HasOne<Conversation>().WithMany().HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade); });
        b.Entity<AIWorkflowToolExecution>(e => { e.HasKey(x => x.Id); e.Property(x => x.ToolCallId).HasMaxLength(100).IsRequired(); e.Property(x => x.ToolName).HasMaxLength(100).IsRequired(); e.Property(x => x.ArgumentsJson).HasColumnType("jsonb").IsRequired(); e.Property(x => x.ResultJson).HasColumnType("jsonb"); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasIndex(x => new { x.WorkflowExecutionId, x.Sequence }).IsUnique(); e.HasOne<AIWorkflowExecution>().WithMany().HasForeignKey(x => x.WorkflowExecutionId).OnDelete(DeleteBehavior.Cascade); });
        b.Entity<Integration>(e => { e.HasKey(x => x.Id); e.Property(x => x.Owner).HasMaxLength(200).IsRequired(); e.Property(x => x.Name).HasMaxLength(120).IsRequired(); e.Property(x => x.ProviderType).HasMaxLength(40).IsRequired(); e.Property(x => x.EncryptedConfiguration).HasMaxLength(20000).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasIndex(x => new { x.Owner, x.Name }).IsUnique(); });
        b.Entity<IntegrationExecution>(e => { e.HasKey(x => x.Id); e.Property(x => x.Operation).HasMaxLength(50).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasIndex(x => new { x.IntegrationId, x.StartedAtUtc }); e.HasOne<Integration>().WithMany().HasForeignKey(x => x.IntegrationId).OnDelete(DeleteBehavior.Cascade); });
        b.Entity<IntegrationWebhookEvent>(e => { e.HasKey(x => x.Id); e.Property(x => x.EventId).HasMaxLength(200).IsRequired(); e.Property(x => x.PayloadHash).HasMaxLength(64).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasIndex(x => new { x.IntegrationId, x.EventId }).IsUnique(); e.HasOne<Integration>().WithMany().HasForeignKey(x => x.IntegrationId).OnDelete(DeleteBehavior.Cascade); });
    }
}
