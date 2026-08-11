using System.Collections.ObjectModel;
using BranchGuard.Application.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BranchGuard.Desktop.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    public ObservableCollection<string> ProtectedBranches { get; } = new();

    [ObservableProperty]
    private string newPattern = string.Empty;

    [ObservableProperty]
    private int staleBranchThresholdDays;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var settings = await _settingsService.LoadAsync();
        ProtectedBranches.Clear();
        foreach (var pattern in settings.ProtectedBranches)
            ProtectedBranches.Add(pattern);
        StaleBranchThresholdDays = settings.StaleBranchThresholdDays;
    }

    [RelayCommand]
    private void AddPattern()
    {
        if (string.IsNullOrWhiteSpace(NewPattern)) return;
        if (!ProtectedBranches.Contains(NewPattern))
            ProtectedBranches.Add(NewPattern);
        NewPattern = string.Empty;
    }

    [RelayCommand]
    private void RemovePattern(string pattern)
    {
        ProtectedBranches.Remove(pattern);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await _settingsService.SaveAsync(new Domain.Entities.AppSettings
        {
            ProtectedBranches = ProtectedBranches.ToList(),
            StaleBranchThresholdDays = StaleBranchThresholdDays
        });
    }
}