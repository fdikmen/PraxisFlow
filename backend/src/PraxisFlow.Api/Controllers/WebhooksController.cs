using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;

[ApiController, AllowAnonymous, Route("api/webhooks")]
public sealed class WebhooksController(IIntegrationService integrations) : ControllerBase
{
    [HttpPost("{id:guid}")]
    public async Task<WebhookProcessingResult> Receive(Guid id, CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(ct);
        var eventId = Request.Headers["X-Event-Id"].ToString();
        var signature = Request.Headers["X-Signature"].ToString();
        return await integrations.ProcessWebhookAsync(id, eventId, signature, payload, ct);
    }
}
