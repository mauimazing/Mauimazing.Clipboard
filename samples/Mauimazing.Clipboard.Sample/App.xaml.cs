namespace Mauimazing.Clipboard.Sample;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	public static void RefreshClipboardState() =>
		(Shell.Current?.CurrentPage as MainPage)?.RefreshClipboardState();

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell());

		window.Activated += static (_, _) => RefreshClipboardState();

		return window;
	}
}
