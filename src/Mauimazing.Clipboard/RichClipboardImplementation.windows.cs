using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using WindowsClipboard = Windows.ApplicationModel.DataTransfer.Clipboard;

namespace Mauimazing.Clipboard;

internal sealed partial class RichClipboardImplementation
{
	private const string PngFormat = "PNG";

	public bool IsSupported => true;

	public bool HasImage => OnMainThread(static () =>
	{
		try
		{
			var content = WindowsClipboard.GetContent();

			return content.Contains(StandardDataFormats.Bitmap) || content.Contains(PngFormat);
		}
		catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
		{
			return false;
		}
	});

	private static partial Task SetImageOnPlatformAsync(byte[] image, CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(() => SetImageOnMainThreadAsync(image, cancellationToken));

	private static partial Task<Stream?> GetImageOnPlatformAsync(CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(() => GetImageOnMainThreadAsync(cancellationToken));

	private static async Task SetImageOnMainThreadAsync(byte[] image, CancellationToken cancellationToken)
	{
		var png = await ToPngAsync(image);
		var bitmap = await CreateStreamAsync(png);
		var pngData = await CreateStreamAsync(png);

		cancellationToken.ThrowIfCancellationRequested();

		var package = new DataPackage { RequestedOperation = DataPackageOperation.Copy };

		package.SetBitmap(RandomAccessStreamReference.CreateFromStream(bitmap));
		package.SetData(PngFormat, pngData);

		WindowsClipboard.SetContent(package);
		WindowsClipboard.Flush();
	}

	private static async Task<Stream?> GetImageOnMainThreadAsync(CancellationToken cancellationToken)
	{
		var content = WindowsClipboard.GetContent();

		if (await ReadPngAsync(content) is { } png)
		{
			return new MemoryStream(png, writable: false);
		}

		if (!content.Contains(StandardDataFormats.Bitmap))
		{
			return null;
		}

		cancellationToken.ThrowIfCancellationRequested();

		var reference = await content.GetBitmapAsync();
		using var bitmap = await reference.OpenReadAsync();
		var decoder = await BitmapDecoder.CreateAsync(bitmap);

		return new MemoryStream(await EncodeAsync(decoder), writable: false);
	}

	private static async Task<byte[]?> ReadPngAsync(DataPackageView content)
	{
		if (!content.Contains(PngFormat))
		{
			return null;
		}

		try
		{
			if (await content.GetDataAsync(PngFormat) is not IRandomAccessStream stream)
			{
				return null;
			}

			using (stream)
			{
				var png = await ReadAsync(stream);

				return ImageContent.IsPng(png) ? png : null;
			}
		}
		catch (Exception exception) when (exception is COMException or InvalidCastException)
		{
			return null;
		}
	}

	private static async Task<byte[]> ToPngAsync(byte[] image)
	{
		using var source = await CreateStreamAsync(image);
		BitmapDecoder decoder;

		try
		{
			decoder = await BitmapDecoder.CreateAsync(source);
		}
		catch (Exception exception) when (exception is not OperationCanceledException)
		{
			throw ImageContent.CreateUndecodableException(exception);
		}

		return ImageContent.IsPng(image) ? image : await EncodeAsync(decoder);
	}

	private static async Task<byte[]> EncodeAsync(BitmapDecoder decoder)
	{
		using var bitmap = await decoder.GetSoftwareBitmapAsync(
			BitmapPixelFormat.Bgra8,
			BitmapAlphaMode.Straight,
			new BitmapTransform(),
			ExifOrientationMode.RespectExifOrientation,
			ColorManagementMode.DoNotColorManage);
		using var png = new InMemoryRandomAccessStream();
		var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, png);

		encoder.SetSoftwareBitmap(bitmap);
		await encoder.FlushAsync();

		return await ReadAsync(png);
	}

	private static async Task<byte[]> ReadAsync(IRandomAccessStream stream)
	{
		using var input = stream.GetInputStreamAt(0).AsStreamForRead();
		using var content = new MemoryStream();

		await input.CopyToAsync(content);

		return content.ToArray();
	}

	private static async Task<InMemoryRandomAccessStream> CreateStreamAsync(byte[] content)
	{
		var stream = new InMemoryRandomAccessStream();

		await stream.WriteAsync(content.AsBuffer());
		stream.Seek(0);

		return stream;
	}

	private static T OnMainThread<T>(Func<T> read) =>
		MainThread.IsMainThread ? read() : MainThread.InvokeOnMainThreadAsync(read).GetAwaiter().GetResult();
}
