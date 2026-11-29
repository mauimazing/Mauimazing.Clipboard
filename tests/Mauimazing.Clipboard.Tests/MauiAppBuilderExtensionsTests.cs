namespace Mauimazing.Clipboard.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingClipboard_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingClipboard(null!));

	[Fact]
	public void UseMauimazingClipboard_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingClipboard());
	}
}
