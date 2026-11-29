using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.Clipboard.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private const string SampleImage = "sample.png";

	private readonly IRichClipboard _richClipboard;

	private bool _isBusy;

	private string _hasImageResult;

	private string _imageStatus;

	private ImageSource? _pastedImage;

	public MainViewModel(IRichClipboard richClipboard)
	{
		ArgumentNullException.ThrowIfNull(richClipboard);

		_richClipboard = richClipboard;

		var device = DeviceInfo.Current;

		IsSupported = richClipboard.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "The clipboard is available" : "The clipboard isn't available";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(RichClipboard.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(richClipboard, RichClipboard.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		CopyImageCommand = new Command(async () => await CopyImageAsync(), () => IsSupported && !IsBusy);
		PasteImageCommand = new Command(async () => await PasteImageAsync(), () => IsSupported && !IsBusy);
		CheckImageCommand = new Command(RefreshHasImage);

		_hasImageResult = FormatBool(richClipboard.HasImage);
		_imageStatus = IsSupported
			? "Tap Copy, or copy an image in another app, and then tap Paste."
			: "This platform has no clipboard that the plugin can use.";
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command CopyImageCommand { get; }

	public Command PasteImageCommand { get; }

	public Command CheckImageCommand { get; }

	public bool IsBusy
	{
		get => _isBusy;
		private set
		{
			if (SetProperty(ref _isBusy, value))
			{
				CopyImageCommand.ChangeCanExecute();
				PasteImageCommand.ChangeCanExecute();
			}
		}
	}

	public string HasImageResult
	{
		get => _hasImageResult;
		private set => SetProperty(ref _hasImageResult, value);
	}

	public string ImageStatus
	{
		get => _imageStatus;
		private set => SetProperty(ref _imageStatus, value);
	}

	public ImageSource? PastedImage
	{
		get => _pastedImage;
		private set
		{
			if (SetProperty(ref _pastedImage, value))
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasPastedImage)));
			}
		}
	}

	public bool HasPastedImage => PastedImage is not null;

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	public void RefreshHasImage() => HasImageResult = FormatBool(_richClipboard.HasImage);

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return "Android has one clipboard that all apps share. It holds images, files and HTML as well as text.";
		}

		if (platform == DevicePlatform.iOS)
		{
			return "iOS has one pasteboard that all apps share. It holds images, files and HTML as well as text.";
		}

		if (platform == DevicePlatform.MacCatalyst)
		{
			return "macOS has one pasteboard that all apps share. It holds images, files and HTML as well as text.";
		}

		if (platform == DevicePlatform.WinUI)
		{
			return "Windows has one clipboard that all apps share. It holds images, files and HTML as well as text.";
		}

		return isSupported
			? "This device has a clipboard that the plugin can use."
			: "The plugin has no clipboard for this platform.";
	}

	private async Task CopyImageAsync()
	{
		IsBusy = true;

		try
		{
			await using var image = await FileSystem.OpenAppPackageFileAsync(SampleImage);

			await _richClipboard.SetImageAsync(image);

			ImageStatus = "The sample image is on the clipboard. Paste it here or in another app.";
		}
		catch (RichClipboardException exception)
		{
			ImageStatus = $"The system didn't copy the image. {exception.Message}";
		}
		catch (Exception exception)
		{
			ImageStatus = $"The image wasn't copied. {exception.Message}";
		}
		finally
		{
			IsBusy = false;
			RefreshHasImage();
		}
	}

	private async Task PasteImageAsync()
	{
		IsBusy = true;

		try
		{
			await using var image = await _richClipboard.GetImageAsync();

			if (image is null)
			{
				PastedImage = null;
				ImageStatus = "The clipboard has no image that the app can read.";

				return;
			}

			using var content = new MemoryStream();
			await image.CopyToAsync(content);
			var png = content.ToArray();

			PastedImage = ImageSource.FromStream(() => new MemoryStream(png));
			ImageStatus = $"Pasted a PNG image of {png.Length / 1024} KB.";
		}
		catch (RichClipboardException exception)
		{
			ImageStatus = $"The system didn't paste the image. {exception.Message}";
		}
		catch (Exception exception)
		{
			ImageStatus = $"The image wasn't pasted. {exception.Message}";
		}
		finally
		{
			IsBusy = false;
			RefreshHasImage();
		}
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

		return true;
	}
}
