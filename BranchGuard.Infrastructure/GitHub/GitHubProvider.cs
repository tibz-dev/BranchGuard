using BranchGuard.Application.Abstractions;
using BranchGuard.Domain.Entities;
using BranchGuard.Domain.Enums;
using BranchGuard.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Octokit;

namespace BranchGuard.Infrastructure.GitHub;

public class GitHubProvider : IGitProvider
{
    private readonly ISecureTokenStore _tokenStore;
    private readonly GitHubOptions _options;
    private const string TokenKey = "github";

    public string ProviderName => "GitHub";

    public GitHubProvider(ISecureTokenStore tokenStore, IOptions<GitHubOptions> options)
    {
        _tokenStore = tokenStore;
        _options = options.Value;
    }

    private async Task<GitHubClient> CreateClientAsync()
    {
        var token = await _tokenStore.GetTokenAsync(TokenKey)
            ?? throw new InvalidOperationException(
                "No GitHub token configured. Add one in Settings before syncing.");

        var client = new GitHubClient(new ProductHeaderValue("BranchGuard"))
        {
            Credentials = new Credentials(token)
        };
        return client;
    }

    public async Task<RepositoryInfo> GetRepositoryInfoAsync()
    {
        var client = await CreateClientAsync();
        var repo = await client.Repository.Get(_options.Owner, _options.Repository);

        return new RepositoryInfo
        {
            Name = repo.Name,
            RemoteUrl = repo.CloneUrl,
            DefaultBranch = repo.DefaultBranch
        };
    }

    public async Task<IReadOnlyList<GitBranch>> GetBranchesAsync()
    {
        var client = await CreateClientAsync();
        var branches = await client.Repository.Branch.GetAll(_options.Owner, _options.Repository);

        return branches
            .Select(b => new GitBranch
            {
                Name = b.Name,
                RemoteExists = true,
                LastCommitSha = b.Commit.Sha
            })
            .ToList();
    }

    public async Task<IReadOnlyList<PullRequestInfo>> GetPullRequestsAsync()
    {
        var client = await CreateClientAsync();

        var request = new PullRequestRequest { State = ItemStateFilter.All };
        var pullRequests = await client.PullRequest.GetAllForRepository(_options.Owner, _options.Repository, request);

        return pullRequests
            .Select(pr => new PullRequestInfo
            {
                Number = pr.Number,
                Title = pr.Title,
                Status = MapStatus(pr),
                Author = pr.User.Login,
                BaseBranch = pr.Base.Ref,
                HeadBranch = pr.Head.Ref,
                CreatedAt = pr.CreatedAt.DateTime,
                UpdatedAt = pr.UpdatedAt.DateTime,
                MergedAt = pr.MergedAt?.DateTime,
                Url = pr.HtmlUrl
            })
            .ToList();
    }

    private static PullRequestStatus MapStatus(PullRequest pr)
    {
        if (pr.Merged) return PullRequestStatus.Merged;
        return pr.State.Value switch
        {
            ItemState.Open => PullRequestStatus.Open,
            ItemState.Closed => PullRequestStatus.Closed,
            _ => PullRequestStatus.Unknown
        };
    }
}