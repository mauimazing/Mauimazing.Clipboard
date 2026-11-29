namespace Mauimazing.Clipboard;

internal sealed partial class RichClipboardImplementation : IRichClipboard
{
	public Task SetImageAsync(Stream image, CancellationToken cancellationToken = default)
	{
		ImageContent.ThrowIfNotReadable(image);

		return ClipboardRequest.GetRejection(IsSupported, cancellationToken) ?? SetImageCoreAsync(image, cancellationToken);
	}

	public Task<Stream?> GetImageAsync(CancellationToken cancellationToken = default) =>
		ClipboardRequest.GetRejection<Stream?>(IsSupported, cancellationToken) ?? GetImageCoreAsync(cancellationToken);

	private static async Task SetImageCoreAsync(Stream image, CancellationToken cancellationToken)
	{
		var content = await ImageContent.ReadAsync(image, cancellationToken).ConfigureAwait(false);

		try
		{
			await SetImageOnPlatformAsync(content, cancellationToken).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (RichClipboardException or InvalidDataException or FeatureNotSupportedException or OperationCanceledException))
		{
			throw new RichClipboardException("The image couldn't be copied to the clipboard.", exception);
		}
	}

	private static async Task<Stream?> GetImageCoreAsync(CancellationToken cancellationToken)
	{
		try
		{
			return await GetImageOnPlatformAsync(cancellationToken).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (RichClipboardException or FeatureNotSupportedException or OperationCanceledException))
		{
			throw new RichClipboardException("The image on the clipboard couldn't be read.", exception);
		}
	}

	private static partial Task SetImageOnPlatformAsync(byte[] image, CancellationToken cancellationToken);

	private static partial Task<Stream?> GetImageOnPlatformAsync(CancellationToken cancellationToken);
}
