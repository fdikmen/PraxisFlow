using FluentValidation;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public record PatientDto(Guid Id, string FirstName, string LastName, DateOnly BirthDate, string Email, string Phone);
public record PracticeInformationDto(string Name, string City, string TimeZone, string OpeningHours, string Description);
public record AppointmentDto(Guid Id, Guid PatientId, string PatientName, string DoctorName, DateTime StartsAtUtc, DateTime EndsAtUtc, string Reason, AppointmentStatus Status);
public record DashboardDto(int TotalPatients, int TodayAppointments, int UpcomingAppointments, int CancelledAppointments, IReadOnlyList<AppointmentDto> RecentAppointments);
public record CreatePatientCommand(string FirstName, string LastName, DateOnly BirthDate, string Email, string Phone);
public record CreateAppointmentCommand(Guid PatientId, string DoctorName, DateTime StartsAtUtc, DateTime EndsAtUtc, string Reason, bool Confirmed = false);
public record RescheduleAppointmentCommand(DateTime StartsAtUtc, DateTime EndsAtUtc, bool Confirmed = false);
public record WorkflowEventDto(DateTime AtUtc, string Step, string Status, string? Detail, int DurationMs = 0, string? Payload = null);
public record ChatRequest(string Message, bool Confirmed = false, Guid? ConversationId = null, string? RequestId = null);
public record ChatResponse(string Reply, IReadOnlyList<WorkflowEventDto> Workflow, AppointmentDto? CreatedAppointment = null, Guid? ConversationId = null);
public record ConversationSummaryDto(Guid Id, DateTime CreatedAtUtc, DateTime UpdatedAtUtc, DateTime? ArchivedAtUtc, string Preview);
public record ConversationMessageDto(int Sequence, string Role, string? Content, DateTime CreatedAtUtc);
public record WorkflowToolExecutionDto(int Sequence, string ToolCallId, string ToolName, string ArgumentsJson, string? ResultJson, string Status, string? Error, int? DurationMs, DateTime CreatedAtUtc);
public record WorkflowToolExecutionInput(string ToolCallId, string ToolName, string ArgumentsJson, string? ResultJson, string Status, string? Error, int DurationMs);
public record WorkflowExecutionDto(Guid Id, string RequestId, string UserMessage, string? AssistantResponse, string Status, string? Error, DateTime StartedAtUtc, DateTime? CompletedAtUtc, int? DurationMs, IReadOnlyList<WorkflowToolExecutionDto> ToolExecutions);
public record ConversationDetailDto(ConversationSummaryDto Conversation, IReadOnlyList<ConversationMessageDto> Messages, IReadOnlyList<WorkflowExecutionDto> Workflows);

public interface IPracticeService
{
    Task<IReadOnlyList<PatientDto>> SearchPatientsAsync(string? search, CancellationToken ct);
    Task<PatientDto?> FindPatientAsync(string search, CancellationToken ct);
    Task<PatientDto> CreatePatientAsync(CreatePatientCommand command, string actor, CancellationToken ct);
    Task<IReadOnlyList<AppointmentDto>> GetAppointmentsAsync(DateOnly? date, CancellationToken ct);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentCommand command, string actor, CancellationToken ct);
    Task<AppointmentDto> RescheduleAppointmentAsync(Guid appointmentId, RescheduleAppointmentCommand command, string actor, CancellationToken ct);
    Task CancelAppointmentAsync(Guid appointmentId, bool confirmed, string actor, CancellationToken ct);
    Task<IReadOnlyList<AppointmentDto>> SearchAvailableAppointmentsAsync(DateTime fromUtc, DateTime toUtc, string? doctorName, CancellationToken ct);
    Task<DashboardDto> GetDashboardAsync(CancellationToken ct);
    Task<IReadOnlyList<WorkflowEventDto>> GetActivityAsync(CancellationToken ct);
    PracticeInformationDto GetPracticeInformation();
}

public interface IConversationService
{
    Task<ConversationSummaryDto> CreateAsync(string owner, CancellationToken ct);
    Task<IReadOnlyList<ConversationSummaryDto>> ListAsync(string owner, CancellationToken ct);
    Task<ConversationDetailDto?> GetAsync(Guid id, string owner, CancellationToken ct);
    Task ArchiveAsync(Guid id, string owner, CancellationToken ct);
    Task DeleteAsync(Guid id, string owner, CancellationToken ct);
    Task<(ConversationSummaryDto Summary, Guid MessageId, AIWorkflowExecution Workflow, bool Existing)> BeginExecutionAsync(string owner, Guid? conversationId, string requestId, string userMessage, CancellationToken ct);
    Task AppendAssistantResultAsync(Guid conversationId, Guid workflowId, string response, IReadOnlyList<WorkflowEventDto> workflow, IReadOnlyList<WorkflowToolExecutionInput> tools, string status, string? error, int durationMs, CancellationToken ct);
}

public sealed class CreatePatientValidator : AbstractValidator<CreatePatientCommand>
{ public CreatePatientValidator() { RuleFor(x => x.FirstName).NotEmpty().MaximumLength(80); RuleFor(x => x.LastName).NotEmpty().MaximumLength(80); RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Phone).NotEmpty().MaximumLength(30); RuleFor(x => x.BirthDate).LessThan(DateOnly.FromDateTime(DateTime.UtcNow)); } }
public sealed class CreateAppointmentValidator : AbstractValidator<CreateAppointmentCommand>
{ public CreateAppointmentValidator() { RuleFor(x => x.PatientId).NotEmpty(); RuleFor(x => x.DoctorName).NotEmpty(); RuleFor(x => x.EndsAtUtc).GreaterThan(x => x.StartsAtUtc); RuleFor(x => x.Reason).NotEmpty().MaximumLength(240); } }
