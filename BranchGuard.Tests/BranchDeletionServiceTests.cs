using BranchGuard.Application.Services;
using BranchGuard.Application.Abstractions;
using BranchGuard.Infrastructure.Git;
using Moq;

namespace BranchGuard.Tests;

public class BranchDeletionServiceTests
{
    [Fact]
    public async Task Preview_SkipsProtectedBranches()
    {
        var gitService = new Mock<IGitService>();
        var matcher = new ProtectedBranchMatcher();
        var protectedPatterns = new[] { "main", "release/*" };

        var service = new BranchDeletionService(gitService.Object, matcher, protectedPatterns);

        var result = await service.PreviewAsync("repo", new[] { "feature/login", "main", "release/2.0" });

        Assert.Contains("feature/login", result.BranchesToDelete);
        Assert.Contains("main", result.SkippedProtected);
        Assert.Contains("release/2.0", result.SkippedProtected);
    }

    [Fact]
    public async Task DryRun_MakesNoDeletionCalls()
    {
        var gitService = new Mock<IGitService>();
        var matcher = new ProtectedBranchMatcher();

        var service = new BranchDeletionService(gitService.Object, matcher, Array.Empty<string>());

        await service.DeleteAsync("repo", new[] { "feature/login" }, dryRun: true);

        gitService.Verify(g => g.DeleteBranchAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
    }
}