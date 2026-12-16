using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PraxisFlow.Api.Controllers;
[ApiController, Authorize, Route("api/integrations")]
public sealed class IntegrationsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { simulated = true, integrations = new object[] { new { name = "Praxis-Kalender", status = "Simuliert verbunden", lastSyncUtc = DateTime.UtcNow.AddMinutes(-12), description = "Lokale Demo eines externen Kalender-Adapters." }, new { name = "Webhook-Eingang", status = "Bereit", lastSyncUtc = (DateTime?)null, description = "Ereignisse werden nur lokal protokolliert." } } });
}
