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

	/// <summary>
	/// Gets a value indicating whether the clipboard holds an image.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The value only says what kind of content the clipboard holds. The system doesn't count that as a paste, so it
	/// neither asks nor tells the user. Use it to turn a paste button on and off. You can read the property from any
	/// thread.
	/// </para>
	/// <para>
	/// Android 10 and later only show the clipboard to the app whose window has the input focus. The value is
	/// <see langword="false"/> while the app is in the background, and also while it comes to the foreground: in
	/// <c>OnResume</c> of the activity and in the <c>Activated</c> event of the .NET MAUI window, the window doesn't
	/// have the focus yet. Read the property in <c>OnWindowFocusChanged</c> of the activity or later, for example
	/// when the user opens the menu with the paste command. Always <see langword="false"/> on platforms where
	/// <see cref="IsSupported"/> is <see langword="false"/>.
	/// </para>
	/// </remarks>
	bool HasImage { get; }

	/// <summary>
	/// Copies an image to the clipboard, where it replaces the current content.
	/// </summary>
	/// <param name="image">
	/// A stream with an encoded image, for example a PNG or JPEG file. Every format that the platform can decode
	/// works. The stream is read from its current position to its end and stays open.
	/// </param>
	/// <param name="cancellationToken">
	/// A token to cancel the copy before the image is on the clipboard. An image that is on the clipboard stays there.
	/// </param>
	/// <returns>A task that completes when the image is on the clipboard.</returns>
	/// <remarks>
	/// <para>
	/// The image goes on the clipboard as PNG, so transparency survives and every app that pastes images can read
	/// it. A PNG stream is copied as it is. Every other format is converted, with the rotation that a photo stores in
	/// its metadata applied to the pixels. Of an animated image, the first frame is copied.
	/// </para>
	/// <para>
	/// On Android, other apps read the image through a content provider that the package adds to the app, so the app
	/// needs no changes to its manifest. The image is kept in the cache folder of the app until the app copies the
	/// next one. You can call this method from any thread.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="image"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="image"/> can't be read.</exception>
	/// <exception cref="InvalidDataException">
	/// <paramref name="image"/> has no data left to read, or the data isn't an image that the platform can decode.
	/// </exception>
	/// <exception cref="FeatureNotSupportedException">
	/// This platform has no clipboard that the API can use. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="RichClipboardException">The system couldn't put the image on the clipboard.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task SetImageAsync(Stream image, CancellationToken cancellationToken = default);

	/// <summary>
	/// Pastes the image that the clipboard holds.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the paste.</param>
	/// <returns>
	/// A task with a stream that holds the image as PNG, or with <see langword="null"/> when the clipboard holds no
	/// image that the app can read. The stream is at its start, and the caller disposes it.
	/// </returns>
	/// <remarks>
	/// <para>
	/// The image is always PNG, whatever format the other app copied. The rotation that a photo stores in its
	/// metadata is applied to the pixels, except on Android 8.1 and earlier, where the system decoder ignores it. Of
	/// an animated image, the first frame is pasted.
	/// </para>
	/// <para>
	/// A paste reads content of the user, and the systems treat it that way. iOS 16 and later ask the user to allow
	/// the paste when the image comes from another app, and the result is <see langword="null"/> when the user
	/// doesn't. Android 12 and later show a short notice when the app pastes what another app copied. Android 10 and
	/// later only show the clipboard to the app whose window has the input focus, so the result is
	/// <see langword="null"/> where <see cref="HasImage"/> is <see langword="false"/> for that reason: in the
	/// background and before the window has the focus. You can call this method from any thread.
	/// </para>
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// This platform has no clipboard that the API can use. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="RichClipboardException">
	/// The clipboard holds an image, but the system couldn't read or decode it.
	/// </exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<Stream?> GetImageAsync(CancellationToken cancellationToken = default);
}
