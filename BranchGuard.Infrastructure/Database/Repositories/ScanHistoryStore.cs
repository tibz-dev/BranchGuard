using Microsoft.EntityFrameworkCore;

namespace BranchGuard.Infrastructure.Database.Repositories;

public class ScanHistoryStore : IScanHistoryStore
{
    private readonly BranchGuardDbContext _db;

    public ScanHistoryStore(BranchGuardDbContext db) => _db = db;

    public async Task<ScanHistoryRecord> StartScanAsync(int repositoryId, DateTime startedAt)
    {
        var record = new ScanHistoryRecord { RepositoryId = repositoryId, StartedAt = startedAt };
        _db.ScanHistory.Add(record);
        await _db.SaveChangesAsync();
        return record;
    }

    public async Task CompleteScanAsync(
        int scanId, DateTime completedAt, int branchCount, int safeCount, int reviewCount, int keepCount)
    {
        var record = await _db.ScanHistory.FindAsync(scanId);
        if (record is null) return;

        record.CompletedAt = completedAt;
        record.BranchCount = branchCount;
        record.SafeCount = safeCount;
        record.ReviewCount = reviewCount;
        record.KeepCount = keepCount;

        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ScanHistoryRecord>> GetHistoryAsync(int repositoryId, int take = 20) =>
        await _db.ScanHistory
            .Where(s => s.RepositoryId == repositoryId)
            .OrderByDescending(s => s.StartedAt)
            .Take(take)
            .ToListAsync();
}