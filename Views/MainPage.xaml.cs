using Okey101Hesapla.Services;
using Okey101Hesapla.ViewModels;

namespace Okey101Hesapla.Views;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel _viewModel;
	private bool _openingModeChecked;

	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;

		// Yerel Debug APK tamamen reklamsızdır. Banner yalnızca Release paketinde oluşturulur.
#if !DEBUG && (ANDROID || IOS)
        var bannerAd = new Plugin.AdMob.BannerAd
        {
            HeightRequest = 50,
            HorizontalOptions = LayoutOptions.Center,
            AdUnitId = AdMobConfig.ActiveBannerAdUnitId
        };
        BannerAdContainer.Content = bannerAd;
#else
        BannerAdContainer.IsVisible = false;
#endif
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadDataCommand.ExecuteAsync(null);
        if (!_openingModeChecked)
        {
            _openingModeChecked = true;
            await _viewModel.EnsureOpeningModeSelectedAsync();
        }
    }

}
