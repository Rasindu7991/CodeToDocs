using CodeToDocs.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeToDocs.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WebhookController : ControllerBase
{
    private readonly IGitHubWebhookService _webhookService;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(IGitHubWebhookService webhookService, ILogger<WebhookController> logger)
    {
        _webhookService = webhookService;
        _logger = logger;
    }

    [HttpPost("github")]
    public async Task<IActionResult> GitHubWebhook()
    {
        var signature = Request.Headers["X-Hub-Signature-256"].ToString();
        
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync();

        try
        {
            await _webhookService.ProcessPushEventAsync(payload, signature);
            return Ok();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing GitHub webhook.");
            return StatusCode(500);
        }
    }
}
