using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BranchGuard.Infrastructure.Database;

public class BranchGuardDbContext : DbContext
{
    public DbSet<RepositoryRecord> Repositories => Set<RepositoryRecord>();
    public DbSet<BranchRecord> Branches => Set<BranchRecord>();
    public DbSet<PullRequestRecord> PullRequests => Set<PullRequestRecord>();
    public DbSet<ScanHistoryRecord> ScanHistory => Set<ScanHistoryRecord>();
    public DbSet<DeletedBranchRecord> DeletedBranches => Set<DeletedBranchRecord>();

    public BranchGuardDbContext(DbContextOptions<BranchGuardDbContext> options) : base(options) { }
}

public class RepositoryRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? RemoteUrl { get; set; }
    public string? Provider { get; set; }
    public string DefaultBranch { get; set; } = "main";
    public DateTime? LastScannedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BranchRecord
{
    public int Id { get; set; }
    public int RepositoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? RemoteName { get; set; }
    public bool RemoteExists { get; set; }
    public bool IsMerged { get; set; }
    public bool IsProtected { get; set; }
    public int SafetyScore { get; set; }
    public string Recommendation { get; set; } = string.Empty;
    public string? LastCommitSha { get; set; }
    public DateTime? LastCommitDate { get; set; }
    public DateTime LastScannedAt { get; set; }
}

public class PullRequestRecord
{
    public int Id { get; set; }
    public int RepositoryId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public int PullRequestNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? MergedAt { get; set; }
    public string? Author { get; set; }
    public string? Url { get; set; }
}

public class ScanHistoryRecord
{
    public int Id { get; set; }
    public int RepositoryId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int BranchCount { get; set; }
    public int SafeCount { get; set; }
    public int ReviewCount { get; set; }
    public int KeepCount { get; set; }
}

public class DeletedBranchRecord
{
    public int Id { get; set; }
    public int RepositoryId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string CommitSha { get; set; } = string.Empty;
    public DateTime DeletedAt { get; set; }
    public bool CanRestore { get; set; }
}