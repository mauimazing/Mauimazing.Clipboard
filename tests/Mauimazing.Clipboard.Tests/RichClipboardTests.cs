using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.Clipboard.Tests;

public sealed class RichClipboardTests : IDisposable
{
	public void Dispose() => RichClipboard.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = RichClipboard.Default;
		var second = RichClipboard.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(RichClipboard.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeRichClipboard();

		RichClipboard.SetDefault(fake);

		Assert.Same(fake, RichClipboard.Default);
	}

	[Fact]
	public void UseMauimazingClipboard_RegistersDefaultAsSingleton()
	{
		var fake = new FakeRichClipboard();
		RichClipboard.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingClipboard();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IRichClipboard>());
	}

	[Fact]
	public void HasImage_OnPlatformNeutralTarget_IsFalse() =>
		Assert.False(RichClipboard.Default.HasImage);

	[Fact]
	public async Task SetImageAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported()
	{
		using var image = new MemoryStream([1, 2, 3]);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			RichClipboard.Default.SetImageAsync(image, TestContext.Current.CancellationToken));
	}

	[Fact]
	public void SetImageAsync_NullStream_ThrowsBeforeItReturnsATask() =>
		Assert.Throws<ArgumentNullException>("image", () =>
		{
			_ = RichClipboard.Default.SetImageAsync(null!, TestContext.Current.CancellationToken);
		});

	[Fact]
	public void SetImageAsync_UnreadableStream_ThrowsBeforeItReturnsATask()
	{
		var image = new MemoryStream([1, 2, 3]);
		image.Dispose();

		Assert.Throws<ArgumentException>("image", () =>
		{
			_ = RichClipboard.Default.SetImageAsync(image, TestContext.Current.CancellationToken);
		});
	}

	[Fact]
	public async Task SetImageAsync_NullStreamAndCanceledToken_ThrowsArgumentNull()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		Assert.Throws<ArgumentNullException>("image", () =>
		{
			_ = RichClipboard.Default.SetImageAsync(null!, cancellationTokenSource.Token);
		});
	}

	[Fact]
	public async Task SetImageAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var image = new MemoryStream([1, 2, 3]);
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = RichClipboard.Default.SetImageAsync(image, cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task SetImageAsync_OnPlatformNeutralTarget_DoesNotReadTheStream()
	{
		using var image = new MemoryStream([1, 2, 3]);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			RichClipboard.Default.SetImageAsync(image, TestContext.Current.CancellationToken));

		Assert.Equal(0, image.Position);
	}

	[Fact]
	public async Task GetImageAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			RichClipboard.Default.GetImageAsync(TestContext.Current.CancellationToken));

	[Fact]
	public async Task GetImageAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = RichClipboard.Default.GetImageAsync(cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	private sealed class FakeRichClipboard : IRichClipboard
	{
		public bool IsSupported => true;

		public bool HasImage => false;

		public Task SetImageAsync(Stream image, CancellationToken cancellationToken = default) => Task.CompletedTask;

		public Task<Stream?> GetImageAsync(CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
	}
}
