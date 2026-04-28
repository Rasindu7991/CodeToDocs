using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using CodeToDocs.Application.Interfaces;
using CodeToDocs.Domain.Models;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace CodeToDocs.Infrastructure.Services;

public class AzureOpenAiService : IAiService
{
    private readonly ChatClient _chatClient;
    private readonly IConfiguration _configuration;

    public AzureOpenAiService(IConfiguration configuration)
    {
        _configuration = configuration;
        var endpoint = new Uri(_configuration["AzureOpenAI:Endpoint"] ?? throw new ArgumentNullException("AzureOpenAI:Endpoint"));
        var key = _configuration["AzureOpenAI:ApiKey"] ?? throw new ArgumentNullException("AzureOpenAI:ApiKey");
        var deployment = _configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4o";

        var client = new AzureOpenAIClient(endpoint, new AzureKeyCredential(key));
        _chatClient = client.GetChatClient(deployment);
    }

    public async Task<string> GenerateReadmeAsync(ProjectMetadata project)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine("You are a expert technical architect. Generate a comprehensive README.md for the following project based on its actual structure and metadata:");
        prompt.AppendLine(JsonSerializer.Serialize(project, new JsonSerializerOptions { WriteIndented = true }));
        prompt.AppendLine("\nInstructions:");
        prompt.AppendLine("1. Be language-agnostic. Analyze the file extensions and metadata to determine the stack (Web, Python, .NET, etc.).");
        prompt.AppendLine("2. Write sections for: Project Title, Description, Core Features, and Architecture.");
        prompt.AppendLine("3. Ensure the description accurately reflects the technologies used.");
        prompt.AppendLine("4. Use professional Markdown.");

        var response = await _chatClient.CompleteChatAsync(prompt.ToString());
        return response.Value.Content[0].Text;
    }

    public async Task<string> GenerateApiReferenceAsync(ClassMetadata classMetadata)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine("Generate a technical API reference in Markdown for the following C# class:");
        prompt.AppendLine(JsonSerializer.Serialize(classMetadata, new JsonSerializerOptions { WriteIndented = true }));
        prompt.AppendLine("\nInclude details for methods, properties, and parameters. Focus on clarity and technical accuracy.");

        var response = await _chatClient.CompleteChatAsync(prompt.ToString());
        return response.Value.Content[0].Text;
    }

    public async Task<string> GenerateChangelogAsync(string gitDiff)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine("You are a senior developer. Generate a concise Markdown changelog based on the following git diff:");
        prompt.AppendLine(gitDiff);
        prompt.AppendLine("\nGroup changes by 'Added', 'Changed', and 'Fixed'.");

        var response = await _chatClient.CompleteChatAsync(prompt.ToString());
        return response.Value.Content[0].Text;
    }
}
