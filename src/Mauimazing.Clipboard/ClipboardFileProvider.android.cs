using Android.Content;

namespace Mauimazing.Clipboard;

[ContentProvider(["${applicationId}" + AuthoritySuffix], Name = "mauimazing.clipboard.ClipboardFileProvider", Exported = false, GrantUriPermissions = true)]
[MetaData("android.support.FILE_PROVIDER_PATHS", Resource = "@xml/mauimazing_clipboard_file_paths")]
internal sealed class ClipboardFileProvider : AndroidX.Core.Content.FileProvider
{
	public const string AuthoritySuffix = ".mauimazing.clipboard";

	public const string CacheFolder = "mauimazing_clipboard";
}
