using BranchGuard.Application.Abstractions;
using BranchGuard.Domain.Entities;

namespace BranchGuard.Infrastructure.GitLab;

public class GitLabProvider : IGitProvider
{
    public string ProviderName => "GitLab";

    // TODO: implement via GitLab REST API + HttpClient, deferred to v2.0 per roadmap
    public Task<RepositoryInfo> GetRepositoryInfoAsync() =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<GitBranch>> GetBranchesAsync() =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<PullRequestInfo>> GetPullRequestsAsync() =>
        throw new NotImplementedException();
}