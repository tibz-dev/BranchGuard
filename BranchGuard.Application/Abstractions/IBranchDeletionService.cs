namespace BranchGuard.Application.Abstractions;

public interface IBranchDeletionService
{
    Task<DryRunResult> PreviewAsync(string repositoryPath, IReadOnlyList<string> branchNames);

    Task DeleteAsync(string repositoryPath, IReadOnlyList<string> branchNames, bool dryRun = false);
}

public record DryRunResult(IReadOnlyList<string> BranchesToDelete, IReadOnlyList<string> SkippedProtected);