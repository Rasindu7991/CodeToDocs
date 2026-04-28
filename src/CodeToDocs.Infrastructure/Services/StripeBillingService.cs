using CodeToDocs.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace CodeToDocs.Infrastructure.Services;

public class StripeBillingService : IBillingService
{
    private readonly IConfiguration _configuration;

    public StripeBillingService(IConfiguration configuration)
    {
        _configuration = configuration;
        StripeConfiguration.ApiKey = _configuration["Stripe:ApiKey"];
    }

    public async Task<string> CreateCheckoutSessionAsync(string userId, string planId)
    {
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    Price = planId,
                    Quantity = 1,
                },
            },
            Mode = "subscription",
            SuccessUrl = _configuration["Stripe:SuccessUrl"] + "?session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = _configuration["Stripe:CancelUrl"],
            ClientReferenceId = userId,
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);
        return session.Url;
    }

    public async Task<bool> HandleWebhookAsync(string json, string signature)
    {
        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                signature,
                _configuration["Stripe:WebhookSecret"]
            );

            if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                // Logic to update user subscription status would go here
            }

            return true;
        }
        catch (StripeException)
        {
            return false;
        }
    }
}
