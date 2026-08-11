namespace BranchGuard.Application.Abstractions;

public interface IProtectedBranchMatcher
{
    bool IsProtected(string branchName, IEnumerable<string> patterns);
}