namespace Mauimazing.Clipboard.Tests;

public sealed class ImageContentTests
{
	private static readonly byte[] _pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

	[Fact]
	public void ThrowIfNotReadable_ReadableStream_DoesNotThrow()
	{
		using var image = new MemoryStream([1, 2, 3]);

		Assert.Null(Record.Exception(() => ImageContent.ThrowIfNotReadable(image)));
	}

	[Fact]
	public void ThrowIfNotReadable_Null_ThrowsArgumentNull() =>
		Assert.Throws<ArgumentNullException>("image", () => ImageContent.ThrowIfNotReadable(null!));

	[Fact]
	public void ThrowIfNotReadable_WriteOnlyStream_ThrowsArgumentException()
	{
		using var image = new WriteOnlyStream();

		Assert.Throws<ArgumentException>("image", () => ImageContent.ThrowIfNotReadable(image));
	}

	[Fact]
	public async Task ReadAsync_SeekableStream_ReturnsAllBytes()
	{
		using var image = new MemoryStream([1, 2, 3]);

		var content = await ImageContent.ReadAsync(image, TestContext.Current.CancellationToken);

		Assert.Equal([1, 2, 3], content);
	}

	[Fact]
	public async Task ReadAsync_StreamNotAtItsStart_ReadsFromTheCurrentPosition()
	{
		using var image = new MemoryStream([1, 2, 3]) { Position = 1 };

		var content = await ImageContent.ReadAsync(image, TestContext.Current.CancellationToken);

		Assert.Equal([2, 3], content);
	}

	[Fact]
	public async Task ReadAsync_NonSeekableStream_ReturnsAllBytes()
	{
		using var image = new ForwardOnlyStream([1, 2, 3]);

		var content = await ImageContent.ReadAsync(image, TestContext.Current.CancellationToken);

		Assert.Equal([1, 2, 3], content);
	}

	[Fact]
	public async Task ReadAsync_LeavesTheStreamOpen()
	{
		using var image = new MemoryStream([1, 2, 3]);

		await ImageContent.ReadAsync(image, TestContext.Current.CancellationToken);

		Assert.True(image.CanRead);
	}

	[Fact]
	public async Task ReadAsync_EmptyStream_ThrowsInvalidData()
	{
		using var image = new MemoryStream();

		await Assert.ThrowsAsync<InvalidDataException>(() =>
			ImageContent.ReadAsync(image, TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task ReadAsync_StreamAtItsEnd_ThrowsInvalidDataThatNamesThePosition()
	{
		using var image = new MemoryStream();
		image.Write([1, 2, 3]);

		var exception = await Assert.ThrowsAsync<InvalidDataException>(() =>
			ImageContent.ReadAsync(image, TestContext.Current.CancellationToken));

		Assert.Contains("Position", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public async Task ReadAsync_CanceledToken_ThrowsOperationCanceled()
	{
		using var image = new MemoryStream([1, 2, 3]);
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
			ImageContent.ReadAsync(image, cancellationTokenSource.Token));
	}

	[Fact]
	public void IsPng_PngSignature_ReturnsTrue() =>
		Assert.True(ImageContent.IsPng([.. _pngSignature, 0x00, 0x00, 0x00, 0x0D]));

	[Fact]
	public void IsPng_SignatureOnly_ReturnsTrue() =>
		Assert.True(ImageContent.IsPng(_pngSignature));

	[Fact]
	public void IsPng_Jpeg_ReturnsFalse() =>
		Assert.False(ImageContent.IsPng([0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46]));

	[Fact]
	public void IsPng_TruncatedSignature_ReturnsFalse() =>
		Assert.False(ImageContent.IsPng(_pngSignature.AsSpan(0, 7)));

	[Fact]
	public void IsPng_Empty_ReturnsFalse() =>
		Assert.False(ImageContent.IsPng([]));

	[Fact]
	public void CreateUndecodableException_KeepsTheInnerException()
	{
		var innerException = new InvalidOperationException();

		Assert.Same(innerException, ImageContent.CreateUndecodableException(innerException).InnerException);
		Assert.Null(ImageContent.CreateUndecodableException().InnerException);
	}

	private sealed class WriteOnlyStream : MemoryStream
	{
		public override bool CanRead => false;
	}

	private sealed class ForwardOnlyStream(byte[] content) : Stream
	{
		private readonly MemoryStream _content = new(content);

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length => throw new NotSupportedException();

		public override long Position
		{
			get => throw new NotSupportedException();
			set => throw new NotSupportedException();
		}

		public override void Flush()
		{
		}

		public override int Read(byte[] buffer, int offset, int count) => _content.Read(buffer, offset, count);

		public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

		public override void SetLength(long value) => throw new NotSupportedException();

		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_content.Dispose();
			}

			base.Dispose(disposing);
		}
	}
}
