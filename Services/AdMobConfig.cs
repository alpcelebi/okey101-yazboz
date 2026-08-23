namespace Okey101Hesapla.Services;

/// <summary>
/// AdMob reklam ID'lerini merkezi olarak yöneten statik sınıf.
/// Android ve iOS platformları için ayrı canlı ID'leri yönetir.
/// </summary>
public static class AdMobConfig
{
#if !DEBUG
    // =============================================
    // PRODUCTION (Canlı) ID'ler
    // =============================================
    
    // --- Android Canlı ID'leri ---
    public const string AndroidAppId = "ca-app-pub-2797060940023450~4198535072";
    public const string AndroidBannerAdUnitId = "ca-app-pub-2797060940023450/5459645853";
    public const string AndroidInterstitialAdUnitId = "ca-app-pub-2797060940023450/1572371733";

    // --- iOS Canlı ID'leri ---
    public const string IosAppId = "ca-app-pub-2797060940023450~5834807801";
    public const string IosBannerAdUnitId = "ca-app-pub-2797060940023450/3803646034";
    public const string IosInterstitialAdUnitId = "ca-app-pub-2797060940023450/5643236119";
#endif

    // =============================================
    // Aktif ID'ler - Platform ve DEBUG/RELEASE'e göre otomatik seçilir
    // =============================================

#if DEBUG
    // Debug modunda reklam yüklenmez
    public static string ActiveBannerAdUnitId => string.Empty;
    public static string ActiveInterstitialAdUnitId => string.Empty;
#else
    public static string ActiveBannerAdUnitId
    {
        get
        {
#if IOS
            return IosBannerAdUnitId;
#else
            return AndroidBannerAdUnitId;
#endif
        }
    }

    public static string ActiveInterstitialAdUnitId
    {
        get
        {
#if IOS
            return IosInterstitialAdUnitId;
#else
            return AndroidInterstitialAdUnitId;
#endif
        }
    }
#endif

    // Interstitial gösterim sıklığı (kaç elde bir)
    public const int InterstitialFrequency = 3;
}
