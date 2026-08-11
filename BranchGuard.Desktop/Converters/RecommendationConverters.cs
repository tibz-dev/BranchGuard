using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using BranchGuard.Domain.Enums;

namespace BranchGuard.Desktop.Converters;

public class RecommendationToBrushConverter : IValueConverter
{
    public static readonly RecommendationToBrushConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            BranchRecommendation.SafeToDelete => new SolidColorBrush(Color.Parse("#3DDC84")),
            BranchRecommendation.NeedsReview => new SolidColorBrush(Color.Parse("#F5B942")),
            BranchRecommendation.Keep => new SolidColorBrush(Color.Parse("#FF6B6B")),
            BranchRecommendation.Protected => new SolidColorBrush(Color.Parse("#8B7FE8")),
            _ => new SolidColorBrush(Color.Parse("#8B93A1"))
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class RecommendationToLabelConverter : IValueConverter
{
    public static readonly RecommendationToLabelConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            BranchRecommendation.SafeToDelete => "SAFE TO DELETE",
            BranchRecommendation.NeedsReview => "NEEDS REVIEW",
            BranchRecommendation.Keep => "KEEP",
            BranchRecommendation.Protected => "PROTECTED",
            _ => "UNKNOWN"
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}