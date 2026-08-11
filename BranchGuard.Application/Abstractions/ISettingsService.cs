using BranchGuard.Domain.Entities;

namespace BranchGuard.Application.Abstractions;

public interface ISettingsService
{
    Task<AppSettings> LoadAsync();
    Task SaveAsync(AppSettings settings);
}