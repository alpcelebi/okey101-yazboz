using Okey101Hesapla.Helpers;

namespace Okey101Hesapla;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		// Kaydedilmiş tema tercihini uygula
		ThemeService.ApplySavedTheme();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}