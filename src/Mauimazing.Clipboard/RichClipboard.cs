namespace Mauimazing.Clipboard;

/// <summary>
/// Provides static access to the <see cref="IRichClipboard"/> implementation for the current platform.
/// </summary>
public static class RichClipboard
{
	private static IRichClipboard? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IRichClipboard"/> implementation for the current platform.
	/// </summary>
	public static IRichClipboard Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new RichClipboardImplementation());

	internal static void SetDefault(IRichClipboard? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
