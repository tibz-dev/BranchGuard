using System.Runtime.InteropServices;
using CredentialManagement;

namespace BranchGuard.Infrastructure.Security;

public class CrossPlatformTokenStore : ISecureTokenStore
{
    public Task SaveTokenAsync(string key, string token)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            using var cred = new Credential
            {
                Target = $"BranchGuard:{key}",
                Username = key,
                Password = token,
                PersistanceType = PersistanceType.LocalComputer
            };
            cred.Save();
            return Task.CompletedTask;
        }

        // TODO macOS: wrap `security add-generic-password` via Process, or use a
        // Keychain interop package (e.g. Keychain.NET), scoped to BranchGuard.
        // TODO Linux: use libsecret via Secret.Service or DBus, scoped to BranchGuard.
        throw new PlatformNotSupportedException("Secure token storage is only implemented for Windows in this version.");
    }

    public Task<string?> GetTokenAsync(string key)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            using var cred = new Credential { Target = $"BranchGuard:{key}" };
            return Task.FromResult(cred.Load() ? cred.Password : null);
        }

        throw new PlatformNotSupportedException("Secure token storage is only implemented for Windows in this version.");
    }

    public Task DeleteTokenAsync(string key)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            using var cred = new Credential { Target = $"BranchGuard:{key}" };
            cred.Delete();
            return Task.CompletedTask;
        }

        throw new PlatformNotSupportedException("Secure token storage is only implemented for Windows in this version.");
    }
}