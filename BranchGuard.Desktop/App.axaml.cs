using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BranchGuard.Application.Abstractions;
using BranchGuard.Application.Services;
using BranchGuard.Infrastructure.Database;
using BranchGuard.Infrastructure.Database.Repositories;
using BranchGuard.Infrastructure.Git;
using BranchGuard.Infrastructure.GitHub;
using BranchGuard.Infrastructure.Security;
using BranchGuard.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BranchGuard.Desktop;

public partial class App : Avalonia.Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IGitService, LibGit2SharpGitService>();
        services.AddSingleton<IGitProvider, GitHubProvider>();
        services.AddSingleton<ISafetyEngine, SafetyEngine>();
        services.AddSingleton<IProtectedBranchMatcher, ProtectedBranchMatcher>();
        services.AddTransient<ViewModels.MainWindowViewModel>();
        services.AddSingleton<ISecureTokenStore, CrossPlatformTokenStore>();
        services.Configure<GitHubOptions>(options =>
        {
            // TODO: populate from Settings screen / saved RepositoryRecord.RemoteUrl parsing
            // rather than hardcoding — placeholder until Settings UI exists
        });
        services.AddScoped<IGitProvider, GitHubProvider>();

        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddTransient<ViewModels.SettingsViewModel>();
        services.AddTransient<Views.SettingsWindow>();

        services.AddSingleton<IReadOnlyList<string>>(sp =>
        {
            var settingsService = sp.GetRequiredService<ISettingsService>();
            var settings = settingsService.LoadAsync().GetAwaiter().GetResult();
            return settings.ProtectedBranches;
        });

        services.AddScoped<IRepositoryScanner, RepositoryScanner>();
        services.AddScoped<IBranchDeletionService, BranchDeletionService>();

        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BranchGuard", "branchguard.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        services.AddDbContext<BranchGuardDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        services.AddScoped<IRepositoryStore, RepositoryStore>();
        services.AddScoped<IScanHistoryStore, ScanHistoryStore>();
        services.AddScoped<IDeletedBranchStore, DeletedBranchStore>();


        Services = services.BuildServiceProvider();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BranchGuardDbContext>();
            db.Database.Migrate();
        }

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Views.MainWindow
            {
                DataContext = Services.GetRequiredService<ViewModels.MainWindowViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}