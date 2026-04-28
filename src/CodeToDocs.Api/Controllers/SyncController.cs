using CodeToDocs.Application.Interfaces;
using CodeToDocs.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeToDocs.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly DocGenerator _docGenerator;
    private readonly IGitHubClientService _githubClientService;
    private readonly ILogger<SyncController> _logger;

    public SyncController(
        DocGenerator docGenerator, 
        IGitHubClientService githubClientService,
        ILogger<SyncController> logger)
    {
        _docGenerator = docGenerator;
        _githubClientService = githubClientService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Sync([FromBody] SyncRequest request)
    {
        if (request.IsRemote && string.IsNullOrEmpty(request.CloneUrl))
        {
            return BadRequest("Clone URL is required for remote sync.");
        }
        if (!request.IsRemote && string.IsNullOrEmpty(request.RepoPath))
        {
            return BadRequest("Repository path is required for local sync.");
        }

        try
        {
            if (request.IsRemote)
            {
                _logger.LogInformation("Remote sync requested for {CloneUrl}", request.CloneUrl);
                
                // Use a stable temp path for the demo/app
                var repoName = request.CloneUrl.Split('/').Last().Replace(".git", "");
                var tempPath = Path.Combine(Path.GetTempPath(), "CodeToDocs", $"manual_{repoName}_{Guid.NewGuid():N}");

                // 1. Clone
                await _githubClientService.CloneRepositoryAsync(request.CloneUrl, tempPath);

                // 2. Generate
                await _docGenerator.GenerateDocumentationAsync(tempPath);

                // 3. Push
                await _githubClientService.CommitAndPushAsync(tempPath, "docs: manual documentation update [skip ci]");

                return Ok(new { message = "Remote sync and push completed successfully." });
            }
            else
            {
                _logger.LogInformation("Local sync requested for {RepoPath}", request.RepoPath);
                await _docGenerator.GenerateDocumentationAsync(request.RepoPath);
                return Ok(new { message = "Local sync completed successfully." });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during sync for {Target}", request.IsRemote ? request.CloneUrl : request.RepoPath);
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }
}

public class SyncRequest
{
    public string? RepoPath { get; set; }
    public bool IsRemote { get; set; }
    public string? CloneUrl { get; set; }
}

