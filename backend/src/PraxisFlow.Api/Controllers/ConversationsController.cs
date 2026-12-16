using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;

[ApiController, Authorize, Route("api/conversations")]
public sealed class ConversationsController(IConversationService conversations) : ControllerBase
{
    private string Owner => User.Identity?.Name ?? "user";

    [HttpPost]
    public Task<ConversationSummaryDto> Create(CancellationToken ct) => conversations.CreateAsync(Owner, ct);

    [HttpGet]
    public Task<IReadOnlyList<ConversationSummaryDto>> List(CancellationToken ct) => conversations.ListAsync(Owner, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationDetailDto>> Get(Guid id, CancellationToken ct)
        => await conversations.GetAsync(id, Owner, ct) is { } result ? result : NotFound();

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct) { await conversations.ArchiveAsync(id, Owner, ct); return NoContent(); }

    // Deletion is explicit and permanent for this conversation and its dependent workflow history.
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) { await conversations.DeleteAsync(id, Owner, ct); return NoContent(); }
}
