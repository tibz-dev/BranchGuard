namespace BranchGuard.Domain.Entities;

public class AppSettings
{
    public List<string> ProtectedBranches { get; set; } = new()
    {
        "main", "master", "develop", "production", "release/*", "hotfix/*"
    };

    public int StaleBranchThresholdDays { get; set; } = 90;

    public bool AutomaticScanning { get; set; } = false;
}