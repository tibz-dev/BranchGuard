using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Abstractions;

public interface ISafetyEngine
{
    BranchAnalysis Analyze(GitBranch branch, PullRequestInfo? pullRequest, RepositoryInfo repositoryInfo);
}