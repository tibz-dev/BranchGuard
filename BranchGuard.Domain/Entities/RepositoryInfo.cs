namespace BranchGuard.Domain.Entities;

public class RepositoryInfo
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? RemoteUrl { get; set; }
    public string DefaultBranch { get; set; } = "main";
    public string? CurrentBranch { get; set; }
}