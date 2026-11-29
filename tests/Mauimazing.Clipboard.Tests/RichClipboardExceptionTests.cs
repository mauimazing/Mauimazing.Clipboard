namespace Mauimazing.Clipboard.Tests;

public sealed class RichClipboardExceptionTests
{
	[Fact]
	public void Constructor_WithoutArguments_HasNoInnerException() =>
		Assert.Null(new RichClipboardException().InnerException);

	[Fact]
	public void Constructor_WithMessage_SetsMessage()
	{
		var exception = new RichClipboardException("message");

		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new RichClipboardException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
