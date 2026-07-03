using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ITAssetManagement.Models;

namespace ITAssetManagement.Converters;

/// <summary>Пустая строка -> Collapsed, непустая -> Visible. Удобно для блоков ошибок.</summary>
public class StringToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Раскрашивает статус актива в бейдж соответствующего цвета.</summary>
public class StatusToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not AssetStatus status) return Brushes.Gray;
        return status switch
        {
            AssetStatus.InUse => new SolidColorBrush(Color.FromRgb(0x2E, 0x9E, 0x5B)),
            AssetStatus.InStock => new SolidColorBrush(Color.FromRgb(0x2E, 0x86, 0xAB)),
            AssetStatus.UnderRepair => new SolidColorBrush(Color.FromRgb(0xD9, 0x8C, 0x1F)),
            AssetStatus.WrittenOff => new SolidColorBrush(Color.FromRgb(0x6B, 0x77, 0x85)),
            AssetStatus.Lost => new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B)),
            _ => Brushes.Gray
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class EnumToRuConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        AssetStatus s => s.ToRu(),
        AssetCategory c => c.ToRu(),
        UserRole r => r.ToRu(),
        HistoryAction a => a.ToRu(),
        _ => value?.ToString() ?? ""
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class InverseBooleanConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool b ? !b : value!;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool b ? !b : value;
}
