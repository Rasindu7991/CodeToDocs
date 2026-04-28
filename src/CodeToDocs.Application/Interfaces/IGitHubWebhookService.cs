namespace CodeToDocs.Application.Interfaces;

public interface IGitHubWebhookService
{
    Task ProcessPushEventAsync(string payload, string signature);
}
