using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Abstractions;

public interface IGitService
{
    Task<RepositoryInfo> GetRepositoryInfoAsync(string path);

    Task<IReadOnlyList<GitBranch>> GetLocalBranchesAsync(string repositoryPath);

    Task<IReadOnlyList<GitBranch>> GetRemoteBranchesAsync(string repositoryPath);

    Task<IReadOnlyList<GitCommit>> GetCommitsAsync(string repositoryPath, string branch);

    Task<bool> IsMergedAsync(string repositoryPath, string branch, string targetBranch);

    Task DeleteBranchAsync(string repositoryPath, string branch, bool force = false);
}