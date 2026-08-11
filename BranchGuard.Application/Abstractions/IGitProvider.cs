using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Abstractions;

public interface IGitProvider
{
    string ProviderName { get; }

    Task<RepositoryInfo> GetRepositoryInfoAsync();

    Task<IReadOnlyList<GitBranch>> GetBranchesAsync();

    Task<IReadOnlyList<PullRequestInfo>> GetPullRequestsAsync();
}