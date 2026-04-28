namespace CodeToDocs.Application.Interfaces;

public interface IGitHubClientService
{
    Task CloneRepositoryAsync(string cloneUrl, string localPath);
    Task CommitAndPushAsync(string localPath, string message);
}
