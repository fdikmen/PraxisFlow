using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;

[ApiController, Authorize, Route("api/integrations")]
public sealed class IntegrationsController(IIntegrationService integrations) : ControllerBase
{
    private string Owner => User.Identity?.Name ?? "user";
    [HttpGet] public Task<IReadOnlyList<IntegrationDto>> List(CancellationToken ct) => integrations.ListAsync(Owner, ct);
    [HttpGet("{id:guid}")] public async Task<ActionResult<IntegrationDetailDto>> Get(Guid id, CancellationToken ct) => await integrations.GetAsync(id, Owner, ct) is { } result ? result : NotFound();
    [HttpPost] public Task<IntegrationDto> Create(CreateIntegrationCommand command, CancellationToken ct) => integrations.CreateAsync(command, Owner, ct);
    [HttpPut("{id:guid}")] public Task<IntegrationDto> Update(Guid id, UpdateIntegrationCommand command, CancellationToken ct) => integrations.UpdateAsync(id, command, Owner, ct);
    [HttpPost("{id:guid}/enable")] public Task<IntegrationDto> Enable(Guid id, CancellationToken ct) => integrations.SetEnabledAsync(id, true, Owner, ct);
    [HttpPost("{id:guid}/disable")] public Task<IntegrationDto> Disable(Guid id, CancellationToken ct) => integrations.SetEnabledAsync(id, false, Owner, ct);
    [HttpPost("{id:guid}/test")] public Task<IntegrationDetailDto> Test(Guid id, CancellationToken ct) => integrations.TestConnectionAsync(id, Owner, ct);
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id, CancellationToken ct) { await integrations.DeleteAsync(id, Owner, ct); return NoContent(); }
}
