using Microsoft.Extensions.Logging;
#if !DEBUG && (ANDROID || IOS)
using Plugin.AdMob;
#endif
using Okey101Hesapla.Data;
using Okey101Hesapla.Services;
using Okey101Hesapla.ViewModels;
using Okey101Hesapla.Views;
using SQLitePCL;

namespace Okey101Hesapla;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
        // sqlite-net-pcl / SQLitePCLRaw require explicit init on some platforms.
        Batteries_V2.Init();

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if !DEBUG && (ANDROID || IOS)
        // Canlı AdMob SDK'sı sadece yayın paketinde başlatılır.
        builder.UseAdMob();
#endif

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<GameService>();
        builder.Services.AddSingleton<AdService>();
        builder.Services.AddSingleton<ShareService>();
        
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<HistoryPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
