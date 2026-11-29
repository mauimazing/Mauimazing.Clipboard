namespace Mauimazing.Clipboard;

/// <summary>
/// The exception that is thrown when the system can't copy content to the clipboard or read content from it.
/// </summary>
/// <remarks>
/// <see cref="Exception.Message"/> says what failed, and <see cref="Exception.InnerException"/> is the error of the
/// platform when there is one.
/// </remarks>
public sealed class RichClipboardException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="RichClipboardException"/> class.
	/// </summary>
	public RichClipboardException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RichClipboardException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public RichClipboardException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RichClipboardException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public RichClipboardException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}
}
