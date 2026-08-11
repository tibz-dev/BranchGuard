using BranchGuard.Application.Abstractions;

namespace BranchGuard.Infrastructure.Git;

public class ProtectedBranchMatcher : IProtectedBranchMatcher
{
    public bool IsProtected(string branchName, IEnumerable<string> patterns)
    {
        foreach (var pattern in patterns)
        {
            if (pattern.EndsWith("/*"))
            {
                var prefix = pattern[..^1]; // keep trailing "/"
                if (branchName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            else if (string.Equals(branchName, pattern, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}