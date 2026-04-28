using CodeToDocs.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Octokit;
using System.Diagnostics;

namespace CodeToDocs.Infrastructure.Services;

public class GitHubClientService : IGitHubClientService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GitHubClientService> _logger;
    private readonly GitHubClient _githubClient;

    public GitHubClientService(IConfiguration configuration, ILogger<GitHubClientService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _githubClient = new GitHubClient(new ProductHeaderValue("CodeToDocsAI"));
        
        var token = _configuration["GitHub:AccessToken"];
        if (!string.IsNullOrEmpty(token))
        {
            _githubClient.Credentials = new Credentials(token);
        }
    }

    public async Task CloneRepositoryAsync(string cloneUrl, string localPath)
    {
        _logger.LogInformation("Cloning repository {CloneUrl} to {LocalPath}", cloneUrl, localPath);

        if (Directory.Exists(localPath))
        {
            Directory.Delete(localPath, true);
        }

        // Using git command line for simplicity in this micro-SAAS
        var processInfo = new ProcessStartInfo("git", $"clone {cloneUrl} {localPath}")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(processInfo);
        await process!.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            var error = await process.StandardError.ReadToEndAsync();
            _logger.LogError("Failed to clone repository: {Error}", error);
            throw new Exception($"Git clone failed: {error}");
        }
    }

    public async Task CommitAndPushAsync(string localPath, string message)
    {
        _logger.LogInformation("Committing and pushing changes in {LocalPath}", localPath);

        async Task RunGitCommand(string args)
        {
            var processInfo = new ProcessStartInfo("git", args)
            {
                WorkingDirectory = localPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var process = Process.Start(processInfo);
            await process!.WaitForExitAsync();
            if (process.ExitCode != 0)
            {
                var error = await process.StandardError.ReadToEndAsync();
                throw new Exception($"Git command 'git {args}' failed: {error}");
            }
        }

        await RunGitCommand("add .");
        await RunGitCommand($"commit -m \"{message}\"");
        await RunGitCommand("push");
    }
}
