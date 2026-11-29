namespace Mauimazing.Clipboard;

/// <summary>
/// Copies and pastes content that is more than plain text, such as images, files and HTML.
/// </summary>
/// <remarks>
/// Use <see cref="RichClipboard.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingClipboard(MauiAppBuilder)"/> and inject
/// <see cref="IRichClipboard"/>.
/// </remarks>
public interface IRichClipboard
{
	/// <summary>
	/// Gets a value indicating whether the current platform has a clipboard that this API can use.
	/// </summary>
	/// <remarks>
	/// Always <see langword="true"/> on Android, iOS, Mac Catalyst and Windows, which all have a system clipboard.
	/// Always <see langword="false"/> on every other platform.
	/// </remarks>
	bool IsSupported { get; }
}
