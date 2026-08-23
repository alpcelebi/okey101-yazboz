namespace Okey101Hesapla.Helpers;

/// <summary>
/// Light/Dark tema geçişini yöneten servis.
/// Kullanıcı tercihini Preferences ile kalıcı olarak saklar.
/// </summary>
public static class ThemeService
{
    private const string ThemeKey = "AppTheme";

    public enum ThemeOption
    {
        System,
        Light,
        Dark
    }

    /// <summary>
    /// Kaydedilmiş tema tercihini uygular. App başlangıcında çağrılmalı.
    /// </summary>
    public static void ApplySavedTheme()
    {
        var saved = GetSavedTheme();
        ApplyTheme(saved);
    }

    /// <summary>
    /// Tema tercihini değiştirir ve kaydeder.
    /// </summary>
    public static void SetTheme(ThemeOption option)
    {
        Preferences.Set(ThemeKey, option.ToString());
        ApplyTheme(option);
    }

    /// <summary>
    /// Kaydedilmiş tema tercihini döndürür.
    /// </summary>
    public static ThemeOption GetSavedTheme()
    {
        var saved = Preferences.Get(ThemeKey, ThemeOption.Dark.ToString());
        return Enum.TryParse<ThemeOption>(saved, out var result) ? result : ThemeOption.Dark;
    }

    /// <summary>
    /// Mevcut temayı tersine çevirir (toggle).
    /// System modundaysa Dark'a geçer.
    /// </summary>
    public static ThemeOption ToggleTheme()
    {
        var current = GetSavedTheme();
        var next = current switch
        {
            ThemeOption.Dark => ThemeOption.Light,
            ThemeOption.Light => ThemeOption.Dark,
            ThemeOption.System => ThemeOption.Dark,
            _ => ThemeOption.Dark
        };
        SetTheme(next);
        return next;
    }

    /// <summary>
    /// Mevcut temanın karanlık mı olduğunu döndürür.
    /// </summary>
    public static bool IsDarkTheme()
    {
        var current = GetSavedTheme();
        if (current == ThemeOption.System)
        {
            return Application.Current?.RequestedTheme == AppTheme.Dark;
        }
        return current == ThemeOption.Dark;
    }

    private static void ApplyTheme(ThemeOption option)
    {
        if (Application.Current == null) return;

        Application.Current.UserAppTheme = option switch
        {
            ThemeOption.Light => AppTheme.Light,
            ThemeOption.Dark => AppTheme.Dark,
            ThemeOption.System => AppTheme.Unspecified,
            _ => AppTheme.Dark
        };
    }
}
