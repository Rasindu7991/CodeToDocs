using CodeToDocs.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeToDocs.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpPost("create-checkout-session")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateSessionRequest request)
    {
        var url = await _billingService.CreateCheckoutSessionAsync(request.UserId, request.PlanId);
        return Ok(new { Url = url });
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"];

        var result = await _billingService.HandleWebhookAsync(json, signature);

        if (result) return Ok();
        return BadRequest();
    }
}

public record CreateSessionRequest(string UserId, string PlanId);
