using BranchGuard.Domain.Enums;

namespace BranchGuard.Domain.Entities;

public class PullRequestInfo
{
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public PullRequestStatus Status { get; set; }
    public string Author { get; set; } = string.Empty;
    public string BaseBranch { get; set; } = string.Empty;
    public string HeadBranch { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? MergedAt { get; set; }
    public string Url { get; set; } = string.Empty;
}