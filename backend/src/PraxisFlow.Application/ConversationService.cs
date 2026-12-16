using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public sealed class ConversationService(IPracticeDb db) : IConversationService
{
    public async Task<ConversationSummaryDto> CreateAsync(string owner, CancellationToken ct)
    {
        var conversation = new Conversation(owner);
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync(ct);
        return Summary(conversation, null);
    }

    public async Task<IReadOnlyList<ConversationSummaryDto>> ListAsync(string owner, CancellationToken ct)
        => await db.Conversations.AsNoTracking().Where(x => x.Owner == owner && x.ArchivedAtUtc == null).OrderByDescending(x => x.UpdatedAtUtc).Select(x => new ConversationSummaryDto(x.Id, x.CreatedAtUtc, x.UpdatedAtUtc, x.ArchivedAtUtc, db.ConversationMessages.Where(m => m.ConversationId == x.Id && m.Role == "user").OrderBy(m => m.Sequence).Select(m => m.Content ?? "").FirstOrDefault() ?? "Neue Unterhaltung")).ToListAsync(ct);

    public async Task<ConversationDetailDto?> GetAsync(Guid id, string owner, CancellationToken ct)
    {
        var conversation = await db.Conversations.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.Owner == owner, ct);
        if (conversation is null) return null;
        var messages = await db.ConversationMessages.AsNoTracking().Where(x => x.ConversationId == id).OrderBy(x => x.Sequence).Select(x => new ConversationMessageDto(x.Sequence, x.Role, x.Content, x.CreatedAtUtc)).ToListAsync(ct);
        var workflows = await db.AIWorkflowExecutions.AsNoTracking().Where(x => x.ConversationId == id).OrderByDescending(x => x.StartedAtUtc).Select(x => new WorkflowExecutionDto(x.Id, x.RequestId, x.UserMessage, x.AssistantResponse, x.Status, x.Error, x.StartedAtUtc, x.CompletedAtUtc, x.DurationMs, db.AIWorkflowToolExecutions.Where(t => t.WorkflowExecutionId == x.Id).OrderBy(t => t.Sequence).Select(t => new WorkflowToolExecutionDto(t.Sequence, t.ToolCallId, t.ToolName, t.ArgumentsJson, t.ResultJson, t.Status, t.Error, t.DurationMs, t.CreatedAtUtc)).ToList())).ToListAsync(ct);
        return new(Summary(conversation, messages.FirstOrDefault(x => x.Role == "user")?.Content), messages, workflows);
    }

    public async Task ArchiveAsync(Guid id, string owner, CancellationToken ct)
    {
        var conversation = await Owned(id, owner, ct);
        conversation.Archive();
        await db.SaveChangesAsync(ct);
    }

    // Deletion is an explicit user action and removes only the owner's conversation and its dependent history.
    public async Task DeleteAsync(Guid id, string owner, CancellationToken ct)
    {
        var conversation = await Owned(id, owner, ct);
        db.Conversations.Remove(conversation);
        await db.SaveChangesAsync(ct);
    }

    public async Task<(ConversationSummaryDto Summary, Guid MessageId, AIWorkflowExecution Workflow, bool Existing)> BeginExecutionAsync(string owner, Guid? conversationId, string requestId, string userMessage, CancellationToken ct)
    {
        Conversation conversation;
        if (conversationId is null)
        {
            conversation = new Conversation(owner);
            db.Conversations.Add(conversation);
        }
        else
        {
            conversation = await Owned(conversationId.Value, owner, ct);
            if (conversation.ArchivedAtUtc is not null) throw new DomainException("Archivierte Unterhaltungen können nicht fortgesetzt werden.");
        }

        var existing = await db.AIWorkflowExecutions.AsNoTracking().SingleOrDefaultAsync(x => x.ConversationId == conversation.Id && x.RequestId == requestId, ct);
        if (existing is not null) return (Summary(conversation, userMessage), existing.UserMessageId, existing, true);

        var nextSequence = await db.ConversationMessages.Where(x => x.ConversationId == conversation.Id).Select(x => (int?)x.Sequence).MaxAsync(ct) ?? 0;
        var message = new ConversationMessage(conversation.Id, nextSequence + 1, "user", userMessage);
        var workflow = new AIWorkflowExecution(conversation.Id, message.Id, requestId, userMessage);
        db.ConversationMessages.Add(message);
        db.AIWorkflowExecutions.Add(workflow);
        conversation.Touch();
        await db.SaveChangesAsync(ct);
        return (Summary(conversation, userMessage), message.Id, workflow, false);
    }

    public async Task AppendAssistantResultAsync(Guid conversationId, Guid workflowId, string response, IReadOnlyList<WorkflowEventDto> workflow, IReadOnlyList<WorkflowToolExecutionInput> tools, string status, string? error, int durationMs, CancellationToken ct)
    {
        var conversation = await db.Conversations.SingleAsync(x => x.Id == conversationId, ct);
        var execution = await db.AIWorkflowExecutions.SingleAsync(x => x.Id == workflowId, ct);
        var nextSequence = await db.ConversationMessages.Where(x => x.ConversationId == conversationId).Select(x => (int?)x.Sequence).MaxAsync(ct) ?? 0;
        db.ConversationMessages.Add(new ConversationMessage(conversationId, nextSequence + 1, "assistant", response));
        foreach (var tool in tools.Select((value, index) => new { value, index }))
        {
            var record = new AIWorkflowToolExecution(workflowId, tool.index + 1, tool.value.ToolCallId, tool.value.ToolName, ValidatedJson(tool.value.ArgumentsJson));
            if (tool.value.Status == "Completed") record.Complete(ValidatedJson(tool.value.ResultJson ?? "{}"), tool.value.DurationMs);
            else if (tool.value.Status == "Skipped") record.Skip(tool.value.Error ?? "duplicate_side_effect_prevented");
            else record.Fail(tool.value.Error ?? "Tool execution failed.", tool.value.DurationMs);
            db.AIWorkflowToolExecutions.Add(record);
        }
        if (status == "Completed") execution.Complete(response, durationMs); else execution.Fail(error ?? response, durationMs);
        conversation.Touch();
        await db.SaveChangesAsync(ct);
    }

    private async Task<Conversation> Owned(Guid id, string owner, CancellationToken ct) => await db.Conversations.SingleOrDefaultAsync(x => x.Id == id && x.Owner == owner, ct) ?? throw new KeyNotFoundException("Unterhaltung nicht gefunden.");
    private static ConversationSummaryDto Summary(Conversation conversation, string? preview) => new(conversation.Id, conversation.CreatedAtUtc, conversation.UpdatedAtUtc, conversation.ArchivedAtUtc, preview ?? "Neue Unterhaltung");
    private static string ValidatedJson(string json) { using var document = JsonDocument.Parse(json); return document.RootElement.GetRawText(); }
}
