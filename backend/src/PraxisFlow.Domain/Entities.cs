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

public sealed class Conversation
{
    private Conversation() { }
    public Conversation(string owner) { Id = Guid.NewGuid(); Owner = owner; CreatedAtUtc = DateTime.UtcNow; UpdatedAtUtc = CreatedAtUtc; }
    public Guid Id { get; private set; }
    public string Owner { get; private set; } = "";
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public DateTime? ArchivedAtUtc { get; private set; }
    public void Touch() => UpdatedAtUtc = DateTime.UtcNow;
    public void Archive() { ArchivedAtUtc ??= DateTime.UtcNow; UpdatedAtUtc = DateTime.UtcNow; }
}

public sealed class ConversationMessage
{
    private ConversationMessage() { }
    public ConversationMessage(Guid conversationId, int sequence, string role, string? content)
    { Id = Guid.NewGuid(); ConversationId = conversationId; Sequence = sequence; Role = role; Content = content; CreatedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid ConversationId { get; private set; }
    public int Sequence { get; private set; }
    public string Role { get; private set; } = "";
    public string? Content { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
}

public sealed class AIWorkflowExecution
{
    private AIWorkflowExecution() { }
    public AIWorkflowExecution(Guid conversationId, Guid userMessageId, string requestId, string userMessage)
    { Id = Guid.NewGuid(); ConversationId = conversationId; UserMessageId = userMessageId; RequestId = requestId; UserMessage = userMessage; Status = "Running"; StartedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid ConversationId { get; private set; }
    public Guid UserMessageId { get; private set; }
    public string RequestId { get; private set; } = "";
    public string UserMessage { get; private set; } = "";
    public string? AssistantResponse { get; private set; }
    public string Status { get; private set; } = "Running";
    public string? Error { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public int? DurationMs { get; private set; }
    public void Complete(string response, int durationMs) { AssistantResponse = response; Status = "Completed"; CompletedAtUtc = DateTime.UtcNow; DurationMs = durationMs; }
    public void Fail(string error, int durationMs) { Error = error; Status = "Failed"; CompletedAtUtc = DateTime.UtcNow; DurationMs = durationMs; }
}

public sealed class AIWorkflowToolExecution
{
    private AIWorkflowToolExecution() { }
    public AIWorkflowToolExecution(Guid workflowExecutionId, int sequence, string toolCallId, string toolName, string argumentsJson)
    { Id = Guid.NewGuid(); WorkflowExecutionId = workflowExecutionId; Sequence = sequence; ToolCallId = toolCallId; ToolName = toolName; ArgumentsJson = argumentsJson; Status = "Selected"; CreatedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid WorkflowExecutionId { get; private set; }
    public int Sequence { get; private set; }
    public string ToolCallId { get; private set; } = "";
    public string ToolName { get; private set; } = "";
    public string ArgumentsJson { get; private set; } = "{}";
    public string? ResultJson { get; private set; }
    public string Status { get; private set; } = "Selected";
    public string? Error { get; private set; }
    public int? DurationMs { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public void Complete(string resultJson, int durationMs) { ResultJson = resultJson; Status = "Completed"; DurationMs = durationMs; }
    public void Fail(string error, int durationMs) { Error = error; Status = "Failed"; DurationMs = durationMs; }
    public void Skip(string reason) { Error = reason; Status = "Skipped"; }
}

public sealed class DomainException(string message) : Exception(message);

public sealed class Integration
{
    private Integration() { }
    public Integration(string owner, string name, string providerType, string encryptedConfiguration, bool enabled)
    { Id = Guid.NewGuid(); Owner = owner; Name = name; ProviderType = providerType; EncryptedConfiguration = encryptedConfiguration; Enabled = enabled; Status = enabled ? "NotTested" : "Disabled"; CreatedAtUtc = DateTime.UtcNow; UpdatedAtUtc = CreatedAtUtc; }
    public Guid Id { get; private set; }
    public string Owner { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string ProviderType { get; private set; } = "";
    public string EncryptedConfiguration { get; private set; } = "";
    public bool Enabled { get; private set; }
    public string Status { get; private set; } = "NotTested";
    public DateTime? LastConnectionTestUtc { get; private set; }
    public DateTime? LastSuccessfulSyncUtc { get; private set; }
    public string? LastError { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public void Update(string name, string providerType, string encryptedConfiguration, bool enabled) { Name = name; ProviderType = providerType; EncryptedConfiguration = encryptedConfiguration; Enabled = enabled; Status = enabled ? "NotTested" : "Disabled"; LastError = null; UpdatedAtUtc = DateTime.UtcNow; }
    public void SetEnabled(bool enabled) { Enabled = enabled; Status = enabled ? "NotTested" : "Disabled"; UpdatedAtUtc = DateTime.UtcNow; }
    public void ConnectionSucceeded() { Status = "Connected"; LastConnectionTestUtc = DateTime.UtcNow; LastSuccessfulSyncUtc = LastConnectionTestUtc; LastError = null; UpdatedAtUtc = DateTime.UtcNow; }
    public void ConnectionFailed(string error) { Status = "Error"; LastConnectionTestUtc = DateTime.UtcNow; LastError = error; UpdatedAtUtc = DateTime.UtcNow; }
}

public sealed class IntegrationExecution
{
    private IntegrationExecution() { }
    public IntegrationExecution(Guid integrationId, string operation) { Id = Guid.NewGuid(); IntegrationId = integrationId; Operation = operation; Status = "Running"; StartedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid IntegrationId { get; private set; }
    public string Operation { get; private set; } = "";
    public string Status { get; private set; } = "Running";
    public string? Error { get; private set; }
    public string? Detail { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public int? DurationMs { get; private set; }
    public void Complete(string detail, int durationMs) { Status = "Completed"; Detail = detail; CompletedAtUtc = DateTime.UtcNow; DurationMs = durationMs; }
    public void Fail(string error, int durationMs) { Status = "Failed"; Error = error; CompletedAtUtc = DateTime.UtcNow; DurationMs = durationMs; }
}

public sealed class IntegrationWebhookEvent
{
    private IntegrationWebhookEvent() { }
    public IntegrationWebhookEvent(Guid integrationId, string eventId, string payloadHash) { Id = Guid.NewGuid(); IntegrationId = integrationId; EventId = eventId; PayloadHash = payloadHash; Status = "Processing"; ReceivedAtUtc = DateTime.UtcNow; }
    public Guid Id { get; private set; }
    public Guid IntegrationId { get; private set; }
    public string EventId { get; private set; } = "";
    public string PayloadHash { get; private set; } = "";
    public string Status { get; private set; } = "Processing";
    public string? Error { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; }
    public DateTime? ProcessedAtUtc { get; private set; }
    public void Complete() { Status = "Processed"; ProcessedAtUtc = DateTime.UtcNow; }
    public void Fail(string error) { Status = "Failed"; Error = error; ProcessedAtUtc = DateTime.UtcNow; }
}
