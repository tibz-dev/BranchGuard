namespace BranchGuard.Infrastructure.Database.Repositories;

public interface IDeletedBranchStore
{
    Task RecordAsync(int repositoryId, string branchName, string commitSha, DateTime deletedAt, bool canRestore);

    Task<IReadOnlyList<DeletedBranchRecord>> GetRestorableAsync(int repositoryId);

    Task MarkRestoredAsync(int deletedBranchId);
}