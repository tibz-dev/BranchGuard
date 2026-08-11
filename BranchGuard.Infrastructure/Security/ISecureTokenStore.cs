namespace BranchGuard.Infrastructure.Security;

public interface ISecureTokenStore
{
    Task SaveTokenAsync(string key, string token);
    Task<string?> GetTokenAsync(string key);
    Task DeleteTokenAsync(string key);
}