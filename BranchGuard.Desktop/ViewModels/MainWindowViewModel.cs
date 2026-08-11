using BranchGuard.Application.Abstractions;
using BranchGuard.Desktop.Views;
using BranchGuard.Domain.Entities;
using BranchGuard.Domain.Enums;
using BranchGuard.Infrastructure.Database;
using BranchGuard.Infrastructure.Database.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace BranchGuard.Desktop.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IRepositoryScanner _scanner;
    private readonly IBranchDeletionService _deletionService;
    private readonly IRepositoryStore _repositoryStore;
    private readonly IScanHistoryStore _scanHistoryStore;
    private readonly IDeletedBranchStore _deletedBranchStore;

    [ObservableProperty]
    private string? repositoryPath;

    [ObservableProperty]
    private DryRunResult? cleanupPreview;

    [ObservableProperty]
    private bool isScanning;

    [ObservableProperty]
    private int safeCount;

    [ObservableProperty]
    private int reviewCount;

    [ObservableProperty]
    private int keepCount;

    [ObservableProperty]
    private int protectedCount;

    public ObservableCollection<BranchAnalysis> Branches { get; } = new();
    public ObservableCollection<string> SelectedBranchNames { get; } = new();

    private int _currentRepositoryId;

    public MainWindowViewModel(
        IRepositoryScanner scanner,
        IBranchDeletionService deletionService,
        IRepositoryStore repositoryStore,
        IScanHistoryStore scanHistoryStore,
        IDeletedBranchStore deletedBranchStore)
    {
        _scanner = scanner;
        _deletionService = deletionService;
        _repositoryStore = repositoryStore;
        _scanHistoryStore = scanHistoryStore;
        _deletedBranchStore = deletedBranchStore;
    }

    [RelayCommand]
    private async Task ScanRepositoryAsync()
    {
        if (string.IsNullOrWhiteSpace(RepositoryPath)) return;

        IsScanning = true;
        try
        {
            var repoRecord = await _repositoryStore.UpsertAsync(new RepositoryRecord
            {
                Name = System.IO.Path.GetFileName(RepositoryPath.TrimEnd('/', '\\')),
                Path = RepositoryPath
            });
            _currentRepositoryId = repoRecord.Id;

            var scanRecord = await _scanHistoryStore.StartScanAsync(_currentRepositoryId, System.DateTime.UtcNow);

            var results = await _scanner.ScanAsync(RepositoryPath);

            Branches.Clear();
            foreach (var analysis in results)
                Branches.Add(analysis);

            await _scanHistoryStore.CompleteScanAsync(
                scanRecord.Id,
                System.DateTime.UtcNow,
                branchCount: results.Count,
                safeCount: results.Count(r => r.Recommendation == BranchRecommendation.SafeToDelete),
                reviewCount: results.Count(r => r.Recommendation == BranchRecommendation.NeedsReview),
                keepCount: results.Count(r => r.Recommendation == BranchRecommendation.Keep));

            await _repositoryStore.UpdateLastScannedAsync(_currentRepositoryId, System.DateTime.UtcNow);

            SafeCount = Branches.Count(b => b.Recommendation == BranchRecommendation.SafeToDelete);
            ReviewCount = Branches.Count(b => b.Recommendation == BranchRecommendation.NeedsReview);
            KeepCount = Branches.Count(b => b.Recommendation == BranchRecommendation.Keep);
            ProtectedCount = Branches.Count(b => b.Recommendation == BranchRecommendation.Protected);
        }
        finally
        {
            IsScanning = false;
        }
    }

    [RelayCommand]
    private async Task PreviewCleanupAsync()
    {
        if (string.IsNullOrWhiteSpace(RepositoryPath) || SelectedBranchNames.Count == 0) return;

        CleanupPreview = await _deletionService.PreviewAsync(RepositoryPath, SelectedBranchNames.ToList());
    }

    [RelayCommand]
    private void OpenSettings()
    {
        var settingsWindow = App.Services.GetRequiredService<SettingsWindow>();
        settingsWindow.DataContext = App.Services.GetRequiredService<SettingsViewModel>();
        settingsWindow.Show();
    }

    [RelayCommand]
    private async Task ConfirmCleanupAsync()
    {
        if (string.IsNullOrWhiteSpace(RepositoryPath) || CleanupPreview is null) return;

        await _deletionService.DeleteAsync(RepositoryPath, CleanupPreview.BranchesToDelete, dryRun: false);

        foreach (var branchName in CleanupPreview.BranchesToDelete)
        {
            var analysis = Branches.FirstOrDefault(b => b.Branch.Name == branchName);
            await _deletedBranchStore.RecordAsync(
                _currentRepositoryId,
                branchName,
                analysis?.Branch.LastCommitSha ?? string.Empty,
                System.DateTime.UtcNow,
                canRestore: true);
        }

        CleanupPreview = null;
        SelectedBranchNames.Clear();
        await ScanRepositoryAsync();
    }
}