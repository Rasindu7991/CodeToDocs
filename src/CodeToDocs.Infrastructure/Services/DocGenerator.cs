using CodeToDocs.Application.Interfaces;
using CodeToDocs.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CodeToDocs.Infrastructure.Services;

public class DocGenerator
{
    private readonly ICodeParser _codeParser;
    private readonly IAiService _aiService;
    private readonly ILogger<DocGenerator> _logger;

    public DocGenerator(ICodeParser codeParser, IAiService aiService, ILogger<DocGenerator> logger)
    {
        _codeParser = codeParser;
        _aiService = aiService;
        _logger = logger;
    }

    public async Task GenerateDocumentationAsync(string repoPath)
    {
        _logger.LogInformation("Starting documentation generation for {RepoPath}", repoPath);

        // 1. Analyze code
        var projectMetadata = await _codeParser.ParseProjectAsync(repoPath);

        // 2. Generate README
        var readmeContent = await _aiService.GenerateReadmeAsync(projectMetadata);
        var readmePath = Path.Combine(repoPath, "README.md");
        await File.WriteAllTextAsync(readmePath, readmeContent);

        // 3. Generate API references for each class
        var docsDir = Path.Combine(repoPath, "docs", "api");
        Directory.CreateDirectory(docsDir);

        foreach (var classMetadata in projectMetadata.Classes)
        {
            var apiRef = await _aiService.GenerateApiReferenceAsync(classMetadata);
            var apiRefPath = Path.Combine(docsDir, $"{classMetadata.Name}.md");
            await File.WriteAllTextAsync(apiRefPath, apiRef);
        }

        _logger.LogInformation("Documentation generation completed successfully for {RepoPath}", repoPath);
    }
}
