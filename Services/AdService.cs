#if !DEBUG
using Plugin.AdMob.Services;
#endif

namespace Okey101Hesapla.Services;

/// <summary>
/// Yayın paketindeki geçiş reklamlarını yönetir. Debug paketi tamamen reklamsızdır.
/// </summary>
public class AdService
{
#if !DEBUG
    private readonly IInterstitialAdService? _interstitialAdService;
    private int _roundsPlayedSinceLastAd;

    public AdService(IInterstitialAdService? interstitialAdService = null)
    {
        _interstitialAdService = interstitialAdService;
        PrepareNextAd();
    }
#else
    // Debug APK'da Plugin.AdMob servisleri çözümlenmez ve hiçbir reklam isteği yapılmaz.
    public AdService()
    {
    }
#endif

    private void PrepareNextAd()
    {
#if !DEBUG
        try
        {
            _interstitialAdService?.PrepareAd(AdMobConfig.ActiveInterstitialAdUnitId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error preparing interstitial: {ex.Message}");
        }
#endif
    }

    public void OnRoundCompleted()
    {
#if !DEBUG
        _roundsPlayedSinceLastAd++;
        if (_roundsPlayedSinceLastAd >= AdMobConfig.InterstitialFrequency)
        {
            ShowInterstitialAd();
            _roundsPlayedSinceLastAd = 0;
        }
#endif
    }

    public void ShowInterstitialAd()
    {
#if !DEBUG
        try
        {
            if (_interstitialAdService?.IsAdLoaded == true)
            {
                _interstitialAdService.ShowAd();
                PrepareNextAd();
            }
            else
            {
                PrepareNextAd();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error showing interstitial: {ex.Message}");
        }
#endif
    }

    public void ResetRoundCounter()
    {
#if !DEBUG
        _roundsPlayedSinceLastAd = 0;
#endif
    }
}
