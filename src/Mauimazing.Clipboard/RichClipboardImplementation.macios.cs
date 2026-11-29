using CoreFoundation;
using UniformTypeIdentifiers;

namespace Mauimazing.Clipboard;

internal sealed partial class RichClipboardImplementation
{
	public bool IsSupported => true;

	public bool HasImage => OnMainThread(static () => UIPasteboard.General.HasImages);

	private static async partial Task SetImageOnPlatformAsync(byte[] image, CancellationToken cancellationToken)
	{
		var png = await Task.Run(() => ToPngAsync(image, cancellationToken), cancellationToken).ConfigureAwait(false);

		using var data = NSData.FromArray(png);

		cancellationToken.ThrowIfCancellationRequested();

		await MainThread.InvokeOnMainThreadAsync(() => UIPasteboard.General.SetData(data, UTTypes.Png.Identifier)).ConfigureAwait(false);
	}

	private static async partial Task<Stream?> GetImageOnPlatformAsync(CancellationToken cancellationToken)
	{
		var (content, decoded) = await MainThread.InvokeOnMainThreadAsync(ReadImage).ConfigureAwait(false);

		using var image = decoded;

		if (content is null && image is null)
		{
			return null;
		}

		var png = await Task.Run(
			() => content is null ? EncodeAsync(image!, cancellationToken) : ToPngAsync(content, cancellationToken),
			cancellationToken).ConfigureAwait(false);

		return new MemoryStream(png, writable: false);
	}

	private static (byte[]? Content, UIImage? Decoded) ReadImage()
	{
		var pasteboard = UIPasteboard.General;

		if (!pasteboard.HasImages)
		{
			return (null, null);
		}

		if (!pasteboard.Contains([UTTypes.Png.Identifier]))
		{
			return (null, pasteboard.Image);
		}

		using var png = pasteboard.DataForPasteboardType(UTTypes.Png.Identifier);

		return (png?.ToArray(), null);
	}

	private static async Task<byte[]> ToPngAsync(byte[] image, CancellationToken cancellationToken)
	{
		using var data = NSData.FromArray(image);
		using var decoded = UIImage.LoadFromData(data) ?? throw ImageContent.CreateUndecodableException();

		return ImageContent.IsPng(image) && decoded.Orientation == UIImageOrientation.Up
			? image
			: await EncodeAsync(decoded, cancellationToken).ConfigureAwait(false);
	}

	private static async Task<byte[]> EncodeAsync(UIImage image, CancellationToken cancellationToken)
	{
		if (image.Orientation == UIImageOrientation.Up)
		{
			return Encode(image);
		}

		using var upright = await MainThread.InvokeOnMainThreadAsync(() => Redraw(image)).ConfigureAwait(false);

		return await Task.Run(() => Encode(upright), cancellationToken).ConfigureAwait(false);
	}

	private static byte[] Encode(UIImage image)
	{
		using var png = image.AsPNG() ?? throw ImageContent.CreateUndecodableException();

		return png.ToArray();
	}

	private static UIImage Redraw(UIImage image)
	{
		using var format = new UIGraphicsImageRendererFormat
		{
			Scale = image.CurrentScale,
			PreferredRange = UIGraphicsImageRendererFormatRange.Standard,
		};
		using var renderer = new UIGraphicsImageRenderer(image.Size, format);

		return renderer.CreateImage(_ => image.Draw(CGPoint.Empty));
	}

	private static T OnMainThread<T>(Func<T> read)
	{
		if (NSThread.IsMain)
		{
			return read();
		}

		var value = default(T)!;

		DispatchQueue.MainQueue.DispatchSync(() => value = read());

		return value;
	}
}
