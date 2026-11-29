namespace Mauimazing.Clipboard.Sample;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel _viewModel;

	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();

		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	public void RefreshClipboardState() => _viewModel.RefreshHasImage();
}
