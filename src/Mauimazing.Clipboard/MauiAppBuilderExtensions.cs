using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.Clipboard;

/// <summary>
/// Extension methods for registering Mauimazing.Clipboard with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IRichClipboard"/> as a singleton that resolves to <see cref="RichClipboard.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingClipboard(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => RichClipboard.Default);

		return builder;
	}
}
