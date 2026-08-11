namespace BranchGuard.Infrastructure.Database.Repositories;

public interface IScanHistoryStore
{
    Task<ScanHistoryRecord> StartScanAsync(int repositoryId, DateTime startedAt);

    Task CompleteScanAsync(
        int scanId,
        DateTime completedAt,
        int branchCount,
        int safeCount,
        int reviewCount,
        int keepCount);

    Task<IReadOnlyList<ScanHistoryRecord>> GetHistoryAsync(int repositoryId, int take = 20);
}