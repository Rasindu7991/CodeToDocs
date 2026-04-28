using CodeToDocs.Domain.Models;

namespace CodeToDocs.Application.Interfaces;

public interface IAiService
{
    Task<string> GenerateReadmeAsync(ProjectMetadata project);
    Task<string> GenerateApiReferenceAsync(ClassMetadata classMetadata);
    Task<string> GenerateChangelogAsync(string gitDiff);
}
