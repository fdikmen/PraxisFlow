using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;

[ApiController, AllowAnonymous, Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("webhook"), Route("api/webhooks")]
public sealed class WebhooksController(IIntegrationService integrations) : ControllerBase
{
    [HttpPost("{id:guid}")]
    [RequestSizeLimit(1_048_576)]
    public async Task<WebhookProcessingResult> Receive(Guid id, CancellationToken ct)
    {
        if (Request.ContentLength > 1_048_576) throw new PraxisFlow.Domain.DomainException("Webhook-Payload ist zu groß.");
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(ct);
        var eventId = Request.Headers["X-Event-Id"].ToString();
        var signature = Request.Headers["X-Signature"].ToString();
        return await integrations.ProcessWebhookAsync(id, eventId, signature, payload, ct);
    }
}
