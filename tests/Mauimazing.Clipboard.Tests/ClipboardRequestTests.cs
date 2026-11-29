using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.Clipboard.Tests;

public sealed class ClipboardRequestTests
{
	[Fact]
	public void GetRejection_Supported_ReturnsNull()
	{
		Assert.Null(ClipboardRequest.GetRejection(true, TestContext.Current.CancellationToken));
		Assert.Null(ClipboardRequest.GetRejection<Stream?>(true, TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task GetRejection_NotSupported_ReturnsFeatureNotSupported()
	{
		var rejection = ClipboardRequest.GetRejection(false, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => rejection);
	}

	[Fact]
	public async Task GetRejection_WithResultAndNotSupported_ReturnsFeatureNotSupported()
	{
		var rejection = ClipboardRequest.GetRejection<Stream?>(false, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => rejection);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetRejection_CanceledToken_ReturnsCanceledTask(bool isSupported)
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var rejection = ClipboardRequest.GetRejection(isSupported, cancellationTokenSource.Token);

		Assert.NotNull(rejection);
		Assert.True(rejection.IsCanceled);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetRejection_WithResultAndCanceledToken_ReturnsCanceledTask(bool isSupported)
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var rejection = ClipboardRequest.GetRejection<Stream?>(isSupported, cancellationTokenSource.Token);

		Assert.NotNull(rejection);
		Assert.True(rejection.IsCanceled);
	}

	[Fact]
	public void CreateNotSupportedException_NamesThePropertyToCheck() =>
		Assert.Contains("IRichClipboard.IsSupported", ClipboardRequest.CreateNotSupportedException().Message, StringComparison.Ordinal);
}
