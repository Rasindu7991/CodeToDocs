using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CodeToDocs.Application.Interfaces;
using CodeToDocs.Infrastructure.Models.GitHub;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CodeToDocs.Infrastructure.Services;

public class GitHubWebhookService : IGitHubWebhookService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GitHubWebhookService> _logger;
    private readonly IGitHubClientService _githubClientService;
    private readonly DocGenerator _docGenerator;

    public GitHubWebhookService(
        IConfiguration configuration, 
        ILogger<GitHubWebhookService> logger,
        IGitHubClientService githubClientService,
        DocGenerator docGenerator)
    {
        _configuration = configuration;
        _logger = logger;
        _githubClientService = githubClientService;
        _docGenerator = docGenerator;
    }

    public async Task ProcessPushEventAsync(string payload, string signature)
    {
        if (!ValidateSignature(payload, signature))
        {
            _logger.LogWarning("Invalid GitHub webhook signature.");
            throw new UnauthorizedAccessException("Invalid signature.");
        }

        try
        {
            var pushEvent = JsonSerializer.Deserialize<GitHubPushEvent>(payload);
            if (pushEvent == null || pushEvent.Repository == null)
            {
                _logger.LogWarning("Failed to deserialize GitHub push event.");
                return;
            }

            _logger.LogInformation("Processing push to {Repo} on {Ref}.", pushEvent.Repository.FullName, pushEvent.Ref);

            var tempPath = Path.Combine(Path.GetTempPath(), "CodeToDocs", pushEvent.Repository.FullName.Replace("/", "_"));
            
            // 1. Clone
            await _githubClientService.CloneRepositoryAsync(pushEvent.Repository.CloneUrl, tempPath);

            // 2. Generate Docs
            await _docGenerator.GenerateDocumentationAsync(tempPath);

            // 3. Push back
            await _githubClientService.CommitAndPushAsync(tempPath, "docs: auto-generate technical documentation [skip ci]");

            _logger.LogInformation("Successfully updated documentation for {Repo}", pushEvent.Repository.FullName);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error parsing GitHub push event JSON.");
            throw;
        }
    }

    private bool ValidateSignature(string payload, string signature)
    {
        var secret = _configuration["GitHub:WebhookSecret"];
        if (string.IsNullOrEmpty(secret))
        {
            _logger.LogError("GitHub Webhook Secret is not configured.");
            return false;
        }

        if (string.IsNullOrEmpty(signature) || !signature.StartsWith("sha256="))
        {
            return false;
        }

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(payloadBytes);
        var hash = "sha256=" + Convert.ToHexString(hashBytes).ToLower();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(hash),
            Encoding.UTF8.GetBytes(signature));
    }
}
