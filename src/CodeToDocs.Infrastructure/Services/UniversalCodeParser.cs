using System.Text.RegularExpressions;
using CodeToDocs.Application.Interfaces;
using CodeToDocs.Domain.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeToDocs.Infrastructure.Services;

public class UniversalCodeParser : ICodeParser
{
    public async Task<ProjectMetadata> ParseProjectAsync(string projectPath)
    {
        var project = new ProjectMetadata { Name = Path.GetFileName(projectPath) };
        
        // 1. Collect all files to give AI context, excluding common noise
        var allFiles = Directory.GetFiles(projectPath, "*.*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(projectPath, f))
            .Where(f => !f.StartsWith(".git") && !f.Contains("\\bin\\") && !f.Contains("\\obj\\") && !f.Contains("/bin/") && !f.Contains("/obj/") && !f.Contains("node_modules"))
            .ToList();
        
        project.FileList = allFiles;

        // 2. Parse files based on extension
        foreach (var relativePath in allFiles)
        {
            var fullPath = Path.Combine(projectPath, relativePath);
            var extension = Path.GetExtension(fullPath).ToLower();

            if (extension == ".cs")
            {
                var classMetadata = await ParseCSharpFileAsync(fullPath);
                if (classMetadata != null) project.Classes.Add(classMetadata);
            }
            else if (extension == ".js" || extension == ".ts" || extension == ".py")
            {
                var classMetadata = await ParseGenericFileAsync(fullPath, extension);
                if (classMetadata != null) project.Classes.Add(classMetadata);
            }
        }

        return project;
    }

    private async Task<ClassMetadata> ParseCSharpFileAsync(string filePath)
    {
        var code = await File.ReadAllTextAsync(filePath);
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = tree.GetCompilationUnitRoot();

        var classNode = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();
        if (classNode == null) return null;

        var model = new ClassMetadata
        {
            Name = classNode.Identifier.Text,
            Namespace = GetNamespace(classNode),
            Summary = GetSummary(classNode)
        };

        foreach (var methodNode in classNode.Members.OfType<MethodDeclarationSyntax>())
        {
            model.Methods.Add(new MethodMetadata
            {
                Name = methodNode.Identifier.Text,
                ReturnType = methodNode.ReturnType.ToString(),
                Summary = GetSummary(methodNode)
            });
        }

        return model;
    }

    private async Task<ClassMetadata> ParseGenericFileAsync(string filePath, string extension)
    {
        var code = await File.ReadAllTextAsync(filePath);
        var fileName = Path.GetFileName(filePath);
        
        var model = new ClassMetadata
        {
            Name = fileName,
            Summary = $"Source file: {fileName}"
        };

        // Simple regex-based function/class extraction for JS/TS/Py
        string pattern = extension == ".py" 
            ? @"def\s+([a-zA-Z_][a-zA-Z0-9_]*)\s*\(" 
            : @"function\s+([a-zA-Z_][a-zA-Z0-9_]*)\s*\(";

        var matches = Regex.Matches(code, pattern);
        foreach (Match match in matches)
        {
            model.Methods.Add(new MethodMetadata { Name = match.Groups[1].Value });
        }

        return model.Methods.Count > 0 ? model : null;
    }

    private string GetNamespace(ClassDeclarationSyntax classNode)
    {
        var ns = classNode.Parent as NamespaceDeclarationSyntax;
        if (ns != null) return ns.Name.ToString();

        var fileScopedNs = classNode.Parent as FileScopedNamespaceDeclarationSyntax;
        if (fileScopedNs != null) return fileScopedNs.Name.ToString();

        return string.Empty;
    }

    private string GetSummary(SyntaxNode node)
    {
        var xmlComment = node.GetLeadingTrivia()
            .Select(i => i.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .FirstOrDefault();

        if (xmlComment == null) return string.Empty;

        return xmlComment.Content.ToString().Replace("///", "").Trim();
    }
}

