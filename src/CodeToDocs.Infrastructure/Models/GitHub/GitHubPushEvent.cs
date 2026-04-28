using System.Text.Json.Serialization;

namespace CodeToDocs.Infrastructure.Models.GitHub;

public class GitHubPushEvent
{
    [JsonPropertyName("ref")]
    public string Ref { get; set; } = string.Empty;

    [JsonPropertyName("after")]
    public string After { get; set; } = string.Empty;

    [JsonPropertyName("repository")]
    public GitHubRepository Repository { get; set; } = new();

    [JsonPropertyName("commits")]
    public List<GitHubCommit> Commits { get; set; } = new();
}

public class GitHubRepository
{
    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("clone_url")]
    public string CloneUrl { get; set; } = string.Empty;

    [JsonPropertyName("default_branch")]
    public string DefaultBranch { get; set; } = string.Empty;
}

public class GitHubCommit
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("modified")]
    public List<string> Modified { get; set; } = new();

    [JsonPropertyName("added")]
    public List<string> Added { get; set; } = new();

    [JsonPropertyName("removed")]
    public List<string> Removed { get; set; } = new();
}
