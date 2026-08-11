using BranchGuard.Application.Abstractions;
using BranchGuard.Domain.Entities;
using LibGit2Sharp;

namespace BranchGuard.Infrastructure.Git;

public class LibGit2SharpGitService : IGitService
{
    public Task<RepositoryInfo> GetRepositoryInfoAsync(string path)
    {
        using var repo = new Repository(path);

        var defaultBranch = DetermineDefaultBranch(repo);

        var info = new RepositoryInfo
        {
            Path = path,
            Name = Path.GetFileName(path.TrimEnd('/', '\\')),
            RemoteUrl = repo.Network.Remotes.FirstOrDefault()?.Url,
            CurrentBranch = repo.Head.FriendlyName,
            DefaultBranch = defaultBranch
        };
        return Task.FromResult(info);
    }

    private static string DetermineDefaultBranch(Repository repo)
    {
        // Prefer the remote's HEAD (what GitHub/GitLab actually consider default)
        var remoteHead = repo.Branches.FirstOrDefault(b => b.IsRemote && b.FriendlyName.EndsWith("/HEAD"));
        if (remoteHead?.TrackedBranch != null)
            return remoteHead.TrackedBranch.FriendlyName.Split('/').Last();

        // Fall back to common conventions if no remote or no HEAD ref
        foreach (var candidate in new[] { "main", "master", "trunk", "develop" })
        {
            if (repo.Branches[candidate] != null)
                return candidate;
        }

        // Last resort: whatever branch is currently checked out
        return repo.Head.FriendlyName;
    }

    public Task<IReadOnlyList<GitBranch>> GetLocalBranchesAsync(string repositoryPath)
    {
        using var repo = new Repository(repositoryPath);
        var branches = repo.Branches
            .Where(b => !b.IsRemote)
            .Select(b => new GitBranch
            {
                Name = b.FriendlyName,
                RemoteName = b.TrackedBranch?.FriendlyName,
                TracksRemote = b.TrackedBranch != null,
                LastCommitSha = b.Tip?.Sha,
                LastCommitDate = b.Tip?.Author.When.DateTime ?? DateTime.MinValue
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<GitBranch>>(branches);
    }

    public Task<IReadOnlyList<GitBranch>> GetRemoteBranchesAsync(string repositoryPath)
    {
        using var repo = new Repository(repositoryPath);
        var branches = repo.Branches
            .Where(b => b.IsRemote)
            .Select(b => new GitBranch { Name = b.FriendlyName, RemoteExists = true })
            .ToList();

        return Task.FromResult<IReadOnlyList<GitBranch>>(branches);
    }

    public Task<IReadOnlyList<GitCommit>> GetCommitsAsync(string repositoryPath, string branch)
    {
        using var repo = new Repository(repositoryPath);
        var b = repo.Branches[branch];

        if (b == null)
            throw new InvalidOperationException($"Branch '{branch}' was not found in repository at '{repositoryPath}'.");

        var commits = b.Commits
            .Select(c => new GitCommit
            {
                Sha = c.Sha,
                Message = c.MessageShort,
                Author = c.Author.Name,
                Date = c.Author.When.DateTime
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<GitCommit>>(commits);
    }

    public Task<bool> IsMergedAsync(string repositoryPath, string branch, string targetBranch)
    {
        using var repo = new Repository(repositoryPath);
        var source = repo.Branches[branch];
        var target = repo.Branches[targetBranch];
        if (source?.Tip == null || target?.Tip == null) return Task.FromResult(false);

        var mergeBase = repo.ObjectDatabase.FindMergeBase(source.Tip, target.Tip);
        return Task.FromResult(mergeBase?.Sha == source.Tip.Sha);
    }

    public Task DeleteBranchAsync(string repositoryPath, string branch, bool force = false)
    {
        using var repo = new Repository(repositoryPath);
        var b = repo.Branches[branch];
        if (b == null) return Task.CompletedTask;

        // LibGit2Sharp's Remove(Branch) always behaves like `git branch -d`
        // (refuses to delete unmerged branches) — matches our "no force by default" rule.
        if (force)
        {
            // Explicit force path: only reachable if the UI layer requires a
            // confirmation dialog first, per §14 of the brief.
            repo.Refs.Remove(b.CanonicalName);
        }
        else
        {
            repo.Branches.Remove(b);
        }

        return Task.CompletedTask;
    }
}