namespace BranchGuard.Domain.Entities;

public class GitBranch
{
    public string Name { get; set; } = string.Empty;
    public string? RemoteName { get; set; }
    public bool RemoteExists { get; set; }
    public bool IsMerged { get; set; }
    public bool IsProtected { get; set; }
    public bool TracksRemote { get; set; }
    public bool HasUnpushedCommits { get; set; }
    public int UniqueCommitCount { get; set; }
    public int TotalCommitCount { get; set; }
    public string? LastCommitSha { get; set; }
    public DateTime LastCommitDate { get; set; }
}