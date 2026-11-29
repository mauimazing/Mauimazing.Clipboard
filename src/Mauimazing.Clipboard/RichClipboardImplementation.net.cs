namespace Mauimazing.Clipboard;

internal sealed partial class RichClipboardImplementation
{
	public bool IsSupported => false;

	public bool HasImage => false;

	private static partial Task SetImageOnPlatformAsync(byte[] image, CancellationToken cancellationToken) =>
		Task.FromException(ClipboardRequest.CreateNotSupportedException());

	private static partial Task<Stream?> GetImageOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException<Stream?>(ClipboardRequest.CreateNotSupportedException());
}
