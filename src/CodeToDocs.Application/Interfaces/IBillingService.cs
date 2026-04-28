namespace CodeToDocs.Application.Interfaces;

public interface IBillingService
{
    Task<string> CreateCheckoutSessionAsync(string userId, string planId);
    Task<bool> HandleWebhookAsync(string json, string signature);
}
