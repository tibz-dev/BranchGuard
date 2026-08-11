namespace BranchGuard.Infrastructure.Database.Repositories;

public interface IRepositoryStore
{
    Task<RepositoryRecord?> GetByPathAsync(string path);
    Task<IReadOnlyList<RepositoryRecord>> GetAllAsync();
    Task<RepositoryRecord> UpsertAsync(RepositoryRecord record);
    Task UpdateLastScannedAsync(int repositoryId, DateTime scannedAt);
}