using BranchGuard.Application.Abstractions;

namespace BranchGuard.Application.Services;

public class BranchDeletionService : IBranchDeletionService
{
    private readonly IGitService _gitService;
    private readonly IProtectedBranchMatcher _protectedMatcher;
    private readonly IReadOnlyList<string> _protectedPatterns;

    public BranchDeletionService(
        IGitService gitService,
        IProtectedBranchMatcher protectedMatcher,
        IReadOnlyList<string> protectedPatterns)
    {
        _gitService = gitService;
        _protectedMatcher = protectedMatcher;
        _protectedPatterns = protectedPatterns;
    }

    public Task<DryRunResult> PreviewAsync(string repositoryPath, IReadOnlyList<string> branchNames)
    {
        var toDelete = new List<string>();
        var skipped = new List<string>();

        foreach (var name in branchNames)
        {
            if (_protectedMatcher.IsProtected(name, _protectedPatterns))
                skipped.Add(name);
            else
                toDelete.Add(name);
        }

        return Task.FromResult(new DryRunResult(toDelete, skipped));
    }

    public async Task DeleteAsync(string repositoryPath, IReadOnlyList<string> branchNames, bool dryRun = false)
    {
        var preview = await PreviewAsync(repositoryPath, branchNames);

        if (dryRun)
            return; // No changes made — caller uses PreviewAsync result for display

        foreach (var name in preview.BranchesToDelete)
        {
            // Record recovery info BEFORE deleting
            var commits = await _gitService.GetCommitsAsync(repositoryPath, name);
            var lastSha = commits.FirstOrDefault()?.Sha;

            // TODO: persist to DeletedBranches table via repository (Id, RepositoryId,
            // BranchName=name, CommitSha=lastSha, DeletedAt=DateTime.UtcNow, CanRestore=true)

            // Safe delete only — never force by default (see brief §14)
            await _gitService.DeleteBranchAsync(repositoryPath, name, force: false);
        }
    }
}