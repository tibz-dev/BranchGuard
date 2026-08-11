using BranchGuard.Application.Abstractions;
using BranchGuard.Domain.Entities;
using BranchGuard.Domain.Enums;

namespace BranchGuard.Application.Services;

public class SafetyEngine : ISafetyEngine
{
    public BranchAnalysis Analyze(
        GitBranch branch,
        PullRequestInfo? pr,
        RepositoryInfo repoInfo)
    {
        var reasons = new List<string>();
        var warnings = new List<string>();
        int score = 50;

        if (branch.IsProtected)
        {
            return new BranchAnalysis
            {
                Branch = branch,
                PullRequest = pr,
                SafetyScore = 0,
                Recommendation = BranchRecommendation.Protected,
                Reasons = new[] { "Branch matches a protected pattern" },
                Warnings = Array.Empty<string>()
            };
        }

        if (!branch.RemoteExists)
        {
            score += 20;
            reasons.Add("Remote branch no longer exists");
        }

        if (pr?.Status == PullRequestStatus.Merged)
        {
            score += 20;
            reasons.Add($"Pull request #{pr.Number} was merged");
        }

        if (branch.IsMerged)
        {
            score += 15;
            reasons.Add(
                $"Branch is fully merged into {repoInfo.DefaultBranch}");
        }

        if (branch.UniqueCommitCount == 0)
        {
            score += 15;
            reasons.Add("No unique commits detected");
        }
        else
        {
            warnings.Add(
                $"{branch.UniqueCommitCount} commit(s) not present in {repoInfo.DefaultBranch}");

            score -= 20;
        }

        if (pr == null)
        {
            warnings.Add("No merged pull request could be identified");
        }

        if (branch.HasUnpushedCommits)
        {
            warnings.Add("Branch has unpushed local commits");
            score -= 15;
        }

        score = Math.Clamp(score, 0, 100);

        var recommendation = score switch
        {
            >= 85 => BranchRecommendation.SafeToDelete,
            >= 50 => BranchRecommendation.NeedsReview,
            _ => BranchRecommendation.Keep
        };

        return new BranchAnalysis
        {
            Branch = branch,
            PullRequest = pr,
            SafetyScore = score,
            Recommendation = recommendation,
            Reasons = reasons,
            Warnings = warnings
        };
    }
}