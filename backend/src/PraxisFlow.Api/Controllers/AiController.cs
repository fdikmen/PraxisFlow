using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PraxisFlow.Application;

namespace PraxisFlow.Api.Controllers;
[ApiController, Authorize, Route("api/ai")]
public sealed class AiController(IAIAssistantService assistant) : ControllerBase
{
    [HttpPost("chat")]
    public Task<ChatResponse> Chat(ChatRequest request, CancellationToken ct)
    => assistant.ProcessAsync(request, User.Identity?.Name ?? "user", ct);
}
