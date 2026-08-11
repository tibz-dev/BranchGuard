using BranchGuard.Domain.Enums;

namespace BranchGuard.Domain.Entities;

public class BranchAnalysis
{
    public GitBranch Branch { get; set; } = null!;
    public PullRequestInfo? PullRequest { get; set; }
    public int SafetyScore { get; set; }
    public BranchRecommendation Recommendation { get; set; }
    public IReadOnlyList<string> Reasons { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Warnings { get; set; } = Array.Empty<string>();
}