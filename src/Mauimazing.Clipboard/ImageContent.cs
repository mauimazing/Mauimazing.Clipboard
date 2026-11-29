namespace Mauimazing.Clipboard;

internal static class ImageContent
{
	private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

	public static void ThrowIfNotReadable(Stream image)
	{
		ArgumentNullException.ThrowIfNull(image);

		if (!image.CanRead)
		{
			throw new ArgumentException("The stream has to be readable.", nameof(image));
		}
	}

	public static async Task<byte[]> ReadAsync(Stream image, CancellationToken cancellationToken)
	{
		using var content = new MemoryStream();

		await image.CopyToAsync(content, cancellationToken).ConfigureAwait(false);

		if (content.Length == 0)
		{
			throw new InvalidDataException(
				"The stream has no data left to read. A stream is read from its current position, so set Position to 0 when the image was just written to it.");
		}

		return content.ToArray();
	}

	public static bool IsPng(ReadOnlySpan<byte> image) => image.StartsWith(PngSignature);

	public static InvalidDataException CreateUndecodableException(Exception? innerException = null) =>
		new("The data isn't an image that this platform can decode.", innerException);
}
