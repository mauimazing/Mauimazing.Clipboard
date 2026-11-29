namespace Mauimazing.Clipboard.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IRichClipboard richClipboard)
	{
		ArgumentNullException.ThrowIfNull(richClipboard);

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
	}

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
}
