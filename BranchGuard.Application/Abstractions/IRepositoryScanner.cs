using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Abstractions;

public interface IRepositoryScanner
{
    Task<IReadOnlyList<BranchAnalysis>> ScanAsync(string repositoryPath, CancellationToken ct = default);
}