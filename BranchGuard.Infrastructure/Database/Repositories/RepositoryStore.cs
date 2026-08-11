using Microsoft.EntityFrameworkCore;

namespace BranchGuard.Infrastructure.Database.Repositories;

public class RepositoryStore : IRepositoryStore
{
    private readonly BranchGuardDbContext _db;

    public RepositoryStore(BranchGuardDbContext db) => _db = db;

    public Task<RepositoryRecord?> GetByPathAsync(string path) =>
        _db.Repositories.FirstOrDefaultAsync(r => r.Path == path);

    public async Task<IReadOnlyList<RepositoryRecord>> GetAllAsync() =>
        await _db.Repositories.OrderBy(r => r.Name).ToListAsync();

    public async Task<RepositoryRecord> UpsertAsync(RepositoryRecord record)
    {
        var existing = await GetByPathAsync(record.Path);
        if (existing is null)
        {
            _db.Repositories.Add(record);
        }
        else
        {
            existing.Name = record.Name;
            existing.RemoteUrl = record.RemoteUrl;
            existing.Provider = record.Provider;
            existing.DefaultBranch = record.DefaultBranch;
        }

        await _db.SaveChangesAsync();
        return existing ?? record;
    }

    public async Task UpdateLastScannedAsync(int repositoryId, DateTime scannedAt)
    {
        var repo = await _db.Repositories.FindAsync(repositoryId);
        if (repo is null) return;

        repo.LastScannedAt = scannedAt;
        await _db.SaveChangesAsync();
    }
}