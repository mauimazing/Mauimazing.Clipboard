namespace Mauimazing.Clipboard;

internal static class ClipboardRequest
{
	public static Task? GetRejection(bool isSupported, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled(cancellationToken);
		}

		return isSupported ? null : Task.FromException(CreateNotSupportedException());
	}

	public static Task<T>? GetRejection<T>(bool isSupported, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<T>(cancellationToken);
		}

		return isSupported ? null : Task.FromException<T>(CreateNotSupportedException());
	}

	public static FeatureNotSupportedException CreateNotSupportedException() =>
		new($"This platform has no clipboard that the plugin can use. Check {nameof(IRichClipboard)}.{nameof(IRichClipboard.IsSupported)} first.");
}
