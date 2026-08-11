using Microsoft.EntityFrameworkCore;

namespace BranchGuard.Infrastructure.Database.Repositories;

public class DeletedBranchStore : IDeletedBranchStore
{
    private readonly BranchGuardDbContext _db;

    public DeletedBranchStore(BranchGuardDbContext db) => _db = db;

    public async Task RecordAsync(int repositoryId, string branchName, string commitSha, DateTime deletedAt, bool canRestore)
    {
        _db.DeletedBranches.Add(new DeletedBranchRecord
        {
            RepositoryId = repositoryId,
            BranchName = branchName,
            CommitSha = commitSha,
            DeletedAt = deletedAt,
            CanRestore = canRestore
        });
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<DeletedBranchRecord>> GetRestorableAsync(int repositoryId) =>
        await _db.DeletedBranches
            .Where(d => d.RepositoryId == repositoryId && d.CanRestore)
            .OrderByDescending(d => d.DeletedAt)
            .ToListAsync();

    public async Task MarkRestoredAsync(int deletedBranchId)
    {
        var record = await _db.DeletedBranches.FindAsync(deletedBranchId);
        if (record is null) return;

        record.CanRestore = false; // already restored, prevent double-restore
        await _db.SaveChangesAsync();
    }
}