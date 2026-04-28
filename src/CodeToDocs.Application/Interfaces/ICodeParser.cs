using CodeToDocs.Domain.Models;

namespace CodeToDocs.Application.Interfaces;

public interface ICodeParser
{
    Task<ProjectMetadata> ParseProjectAsync(string projectPath);
    Task<ClassMetadata> ParseFileAsync(string filePath);
}
