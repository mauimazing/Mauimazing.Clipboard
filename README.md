# Mauimazing.Clipboard

[![CI](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.Clipboard.svg)](https://www.nuget.org/packages/Mauimazing.Clipboard)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/LICENSE)

Images, files and HTML on the clipboard for .NET MAUI. The clipboard that ships with .NET MAUI only holds text. `IRichClipboard` is one API to copy and paste everything else on Android, iOS, Mac Catalyst and Windows.

## Features

- **Images.** Copy an image to the clipboard, and paste the image that the user copied in another app. A pasted image is always PNG, whatever format the other app copied.
- **One API for every platform.** Shared code uses `IRichClipboard` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the platform has a clipboard that the plugin can use, and `HasImage` whether there is an image to paste.
- **Works next to the .NET MAUI clipboard.** The type is `RichClipboard`, so it never clashes with the `Clipboard` class that every .NET MAUI app imports. Keep using that one for plain text.
- **Dependency injection or static access.** Register with `UseMauimazingClipboard()` and inject `IRichClipboard`, or use `RichClipboard.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Installation

```shell
dotnet add package Mauimazing.Clipboard
```

## Getting started

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Clipboard;

builder
    .UseMauiApp<App>()
    .UseMauimazingClipboard();
```

Then inject `IRichClipboard` wherever you need it:

```csharp
public class EditorViewModel(IRichClipboard richClipboard)
{
    public bool CanPasteImage => richClipboard.HasImage;

    public Task CopyAsync(Stream image) => richClipboard.SetImageAsync(image);

    public Task<Stream?> PasteAsync() => richClipboard.GetImageAsync();
}
```

If you don't use dependency injection, use the static `RichClipboard.Default` instead.

## Copy and paste images

`SetImageAsync` copies an image from a stream. The stream holds an encoded image, for example a PNG or JPEG file:

```csharp
await using var photo = File.OpenRead(path);

await richClipboard.SetImageAsync(photo);
```

`GetImageAsync` pastes the image that is on the clipboard. The result is a stream with a PNG, or `null` when the clipboard has no image:

```csharp
await using var image = await richClipboard.GetImageAsync();

if (image is not null)
{
    using var png = new MemoryStream();
    await image.CopyToAsync(png);

    Preview.Source = ImageSource.FromStream(() => new MemoryStream(png.ToArray()));
}
```

Good to know:

- **Formats.** `SetImageAsync` takes every format that the platform can decode and puts a PNG on the clipboard, so transparency survives and every app that pastes images can read it. `GetImageAsync` converts whatever the other app copied to PNG. Both apply the rotation that a photo stores in its metadata. On Android 8.1 and earlier, the system decoder ignores that rotation.
- **Paste button.** `HasImage` tells you whether there is an image to paste. Reading it doesn't count as a paste, so the system neither asks nor tells the user.
- **Paste prompts.** iOS 16 and later ask the user to allow a paste from another app, and `GetImageAsync` returns `null` when the user doesn't. Android 12 and later show a short notice when the app pastes what another app copied.
- **Focus on Android.** Android 10 and later only show the clipboard to the app whose window has the input focus. In the background, `HasImage` is `false` and `GetImageAsync` returns `null`. The same is true while the app comes to the foreground: in `OnResume` and in the `Activated` event of the .NET MAUI window, the window doesn't have the focus yet. Read `HasImage` in `OnWindowFocusChanged` of your activity, as the [sample app](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/samples/Mauimazing.Clipboard.Sample/Platforms/Android/MainActivity.cs) does, or when the user opens the menu with your paste command.
- **No setup on Android.** Other apps read a copied image through a content provider that the package adds to your app. You don't have to change the manifest.
- **Threads.** You can call everything from any thread.
- **Errors.** `SetImageAsync` fails with an `InvalidDataException` when the stream doesn't hold an image. Both methods fail with a `RichClipboardException` when the system can't reach the clipboard or can't decode its image.

## Platform support

| Platform     | Minimum version | System clipboard                                  | Images go on the clipboard as            |
| ------------ | --------------- | ------------------------------------------------- | ---------------------------------------- |
| Android      | API 21          | `ClipboardManager`                                | A content URI to a PNG file in the cache |
| iOS          | 15.0            | `UIPasteboard`                                    | PNG data                                 |
| Mac Catalyst | 15.0            | `UIPasteboard`                                    | PNG data                                 |
| Windows      | 10.0.17763.0    | `Windows.ApplicationModel.DataTransfer.Clipboard` | A bitmap and the `PNG` format            |

`IRichClipboard.IsSupported` is `true` on all four platforms.

## Sample app

The [`samples`](https://github.com/mauimazing/Mauimazing.Clipboard/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that copies and pastes images with the plugin and shows what it detects on your device. Clone the repository and run it to try the plugin before you add it to your own app:

```shell
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-android
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-ios
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-maccatalyst
```

The [sample README](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/samples/README.md) explains how to run it on Windows.

## Roadmap

- [x] Copy and paste images
- [ ] Copy and paste files
- [ ] Copy HTML with a plain-text fallback
- [ ] Event for clipboard changes
- [ ] Sample app that copies and pastes every format
- [ ] Custom data formats

## Versioning and releases

Mauimazing.Clipboard follows [Semantic Versioning](https://semver.org). Releases are automated with [release-please](https://github.com/googleapis/release-please), and every release comes with release notes on the [releases page](https://github.com/mauimazing/Mauimazing.Clipboard/releases) and in `CHANGELOG.md`.

## Building from source

Requirements: the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`), and for iOS and Mac Catalyst the Xcode version that your workload requires.

```shell
dotnet build Mauimazing.Clipboard.slnx
dotnet test --project tests/Mauimazing.Clipboard.Tests
```

The Windows target only builds on Windows. Platform-specific code uses filename suffixes: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` (iOS and Mac Catalyst), `*.windows.cs` and `*.net.cs` (platform-neutral `net10.0`, used by the unit tests).

## Contributing

Contributions are welcome. PRs are squash-merged and the PR title becomes the commit message, so PR titles must follow [Conventional Commits](https://www.conventionalcommits.org): `feat: …` for new features, `fix: …` for bug fixes, and `feat!: …` for breaking changes. Other types such as `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't trigger a release.

release-please keeps a release PR with the next version and changelog up to date. Merging that PR publishes the package to NuGet.

## Support

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Clipboard/issues).

## License

[MIT](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/LICENSE) © mauimazing
