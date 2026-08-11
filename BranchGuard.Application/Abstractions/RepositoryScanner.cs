using BranchGuard.Application.Abstractions;
using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Services;

public class RepositoryScanner : IRepositoryScanner
{
    private readonly IGitService _gitService;
    private readonly IGitProvider _gitProvider;
    private readonly ISafetyEngine _safetyEngine;
    private readonly IProtectedBranchMatcher _protectedMatcher;
    private readonly IReadOnlyList<string> _protectedPatterns;

    public RepositoryScanner(
        IGitService gitService,
        IGitProvider gitProvider,
        ISafetyEngine safetyEngine,
        IProtectedBranchMatcher protectedMatcher,
        IReadOnlyList<string> protectedPatterns)
    {
        _gitService = gitService;
        _gitProvider = gitProvider;
        _safetyEngine = safetyEngine;
        _protectedMatcher = protectedMatcher;
        _protectedPatterns = protectedPatterns;
    }

    public async Task<IReadOnlyList<BranchAnalysis>> ScanAsync(string repositoryPath, CancellationToken ct = default)
    {
        var repoInfo = await _gitService.GetRepositoryInfoAsync(repositoryPath);
        var localBranches = await _gitService.GetLocalBranchesAsync(repositoryPath);

        // Remote sync is best-effort: a repo with no remote, or a GitHub call that
        // fails (auth/rate-limit/network — see §22), should not abort the whole scan.
        IReadOnlyList<PullRequestInfo> pullRequests = Array.Empty<PullRequestInfo>();
        try
        {
            pullRequests = await _gitProvider.GetPullRequestsAsync();
        }
        catch (Exception)
        {
            // TODO: surface a non-blocking warning to the UI ("Could not reach GitHub —
            // showing local-only analysis") instead of swallowing silently.
        }

        var results = new List<BranchAnalysis>();

        foreach (var branch in localBranches)
        {
            ct.ThrowIfCancellationRequested();

            branch.IsProtected = _protectedMatcher.IsProtected(branch.Name, _protectedPatterns);

            if (!branch.IsProtected)
            {
                branch.IsMerged = await _gitService.IsMergedAsync(repositoryPath, branch.Name, repoInfo.DefaultBranch);

                var commits = await _gitService.GetCommitsAsync(repositoryPath, branch.Name);
                var defaultBranchCommits = await _gitService.GetCommitsAsync(repositoryPath, repoInfo.DefaultBranch);
                var defaultShas = defaultBranchCommits.Select(c => c.Sha).ToHashSet();
                branch.UniqueCommitCount = commits.Count(c => !defaultShas.Contains(c.Sha));
            }

            var matchingPr = pullRequests
                .Where(pr => pr.HeadBranch == branch.Name)
                .OrderByDescending(pr => pr.UpdatedAt)
                .FirstOrDefault();

            var analysis = _safetyEngine.Analyze(branch, matchingPr, repoInfo);
            results.Add(analysis);
        }

        return results;
    }
}