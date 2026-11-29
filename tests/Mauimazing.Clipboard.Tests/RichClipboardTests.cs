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

	private sealed class FakeRichClipboard : IRichClipboard
	{
		public bool IsSupported => true;
	}
}
