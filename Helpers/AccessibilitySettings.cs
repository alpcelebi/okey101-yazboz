using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls.Xaml;

namespace Okey101Hesapla.Helpers;

/// <summary>
/// Uygulama içi büyük yazı tercihini saklar. Sistem yazı ölçeklendirmesine
/// ek olarak ana ekrandaki kritik metinleri okunaklı biçimde büyütür.
/// </summary>
public sealed partial class AccessibilitySettings : ObservableObject
{
    private const string LargeTextKey = "UseLargeText";

    public static AccessibilitySettings Current { get; } = new();

    private AccessibilitySettings()
    {
        _isLargeText = Preferences.Get(LargeTextKey, false);
    }

    [ObservableProperty]
    private bool _isLargeText;

    public double FontScale => IsLargeText ? 1.25 : 1.0;

    partial void OnIsLargeTextChanged(bool value)
    {
        Preferences.Set(LargeTextKey, value);
        OnPropertyChanged(nameof(FontScale));
    }

    public void ToggleLargeText() => IsLargeText = !IsLargeText;
}

/// <summary>
/// XAML'de sabit bir temel puntoyu, kullanıcının büyük yazı tercihiyle çarpar.
/// Örnek: FontSize="{helpers:ScaledFontSize 16}".
/// </summary>
[AcceptEmptyServiceProvider]
public sealed class ScaledFontSizeExtension : IMarkupExtension
{
    public ScaledFontSizeExtension()
    {
    }

    public ScaledFontSizeExtension(double baseSize)
    {
        BaseSize = baseSize;
    }

    public double BaseSize { get; set; }

    public object ProvideValue(IServiceProvider serviceProvider)
    {
        return new Binding(nameof(AccessibilitySettings.FontScale))
        {
            Source = AccessibilitySettings.Current,
            Converter = FontScaleConverter.Instance,
            ConverterParameter = BaseSize
        };
    }
}

internal sealed class FontScaleConverter : IValueConverter
{
    public static FontScaleConverter Instance { get; } = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var scale = value is double fontScale ? fontScale : 1.0;
        var baseSize = parameter switch
        {
            double size => size,
            string text when double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var size) => size,
            _ => 14.0
        };

        return baseSize * scale;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
