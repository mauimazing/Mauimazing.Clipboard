using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using Android.Content;
using Android.Graphics;
using AndroidX.Core.Content;

namespace Mauimazing.Clipboard;

internal sealed partial class RichClipboardImplementation
{
	private const string AnyImage = "image/*";

	public bool IsSupported => true;

	public bool HasImage => GetClipboardManager()?.PrimaryClipDescription?.HasMimeType(AnyImage) == true;

	private static partial Task SetImageOnPlatformAsync(byte[] image, CancellationToken cancellationToken) =>
		Task.Run(() => SetImage(image, cancellationToken), cancellationToken);

	private static partial Task<Stream?> GetImageOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.Run<Stream?>(() => GetImage(cancellationToken), cancellationToken);

	[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(ClipboardFileProvider))]
	private static void SetImage(byte[] image, CancellationToken cancellationToken)
	{
		var context = Application.Context;
		var clipboard = GetClipboardManager()
			?? throw new RichClipboardException("Android gave the app no clipboard service.");
		var cache = context.CacheDir
			?? throw new RichClipboardException("Android gave the app no cache folder.");
		var png = ToPng(image);

		cancellationToken.ThrowIfCancellationRequested();

		using var folder = new Java.IO.File(cache, ClipboardFileProvider.CacheFolder);
		using var file = new Java.IO.File(folder, $"{Guid.NewGuid():N}.png");

		folder.Mkdirs();
		File.WriteAllBytes(file.AbsolutePath, png);

		try
		{
			var uri = FileProvider.GetUriForFile(context, $"{context.PackageName}{ClipboardFileProvider.AuthoritySuffix}", file);

			clipboard.PrimaryClip = ClipData.NewUri(context.ContentResolver, "Image", uri);
		}
		catch
		{
			file.Delete();

			throw;
		}

		DeleteOtherFiles(folder, file.Name);
	}

	private static MemoryStream? GetImage(CancellationToken cancellationToken)
	{
		var context = Application.Context;
		var clip = GetClipboardManager()?.PrimaryClip;

		if (clip?.Description?.HasMimeType(AnyImage) != true || context.ContentResolver is not { } resolver)
		{
			return null;
		}

		for (var index = 0; index < clip.ItemCount; index++)
		{
			if (clip.GetItemAt(index)?.Uri is not { } uri
				|| resolver.GetType(uri)?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) != true)
			{
				continue;
			}

			cancellationToken.ThrowIfCancellationRequested();

			using var input = resolver.OpenInputStream(uri)
				?? throw new RichClipboardException("Android couldn't open the image on the clipboard.");
			using var content = new MemoryStream();

			input.CopyTo(content);

			return new MemoryStream(ToPng(content.ToArray()), writable: false);
		}

		return null;
	}

	private static byte[] ToPng(byte[] image)
	{
		using var bounds = new BitmapFactory.Options { InJustDecodeBounds = true };

		BitmapFactory.DecodeByteArray(image, 0, image.Length, bounds);

		if (bounds.OutWidth <= 0 || bounds.OutHeight <= 0)
		{
			throw ImageContent.CreateUndecodableException();
		}

		if (ImageContent.IsPng(image))
		{
			return image;
		}

		using var bitmap = Decode(image) ?? throw ImageContent.CreateUndecodableException();

		try
		{
			using var png = new MemoryStream();

			if (!bitmap.Compress(Bitmap.CompressFormat.Png!, 100, png))
			{
				throw ImageContent.CreateUndecodableException();
			}

			return png.ToArray();
		}
		finally
		{
			bitmap.Recycle();
		}
	}

	private static Bitmap? Decode(byte[] image)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(28))
		{
			return BitmapFactory.DecodeByteArray(image, 0, image.Length);
		}

		try
		{
			using var buffer = Java.Nio.ByteBuffer.Wrap(image);
			using var source = ImageDecoder.CreateSource(buffer);
			using var allocator = new SoftwareAllocator();

			return ImageDecoder.DecodeBitmap(source, allocator);
		}
		catch (Java.IO.IOException exception)
		{
			throw ImageContent.CreateUndecodableException(exception);
		}
	}

	private static void DeleteOtherFiles(Java.IO.File folder, string keep)
	{
		foreach (var file in folder.ListFiles() ?? [])
		{
			using (file)
			{
				if (!string.Equals(file.Name, keep, StringComparison.Ordinal))
				{
					file.Delete();
				}
			}
		}
	}

	private static ClipboardManager? GetClipboardManager() =>
		Application.Context.GetSystemService(Context.ClipboardService) as ClipboardManager;

	[SupportedOSPlatform("android28.0")]
	private sealed class SoftwareAllocator : Java.Lang.Object, ImageDecoder.IOnHeaderDecodedListener
	{
		public void OnHeaderDecoded(ImageDecoder decoder, ImageDecoder.ImageInfo info, ImageDecoder.Source source) =>
			decoder.Allocator = ImageDecoderAllocator.Software;
	}
}
