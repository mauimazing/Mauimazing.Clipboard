# Mauimazing.Clipboard

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.Clipboard)](https://www.nuget.org/packages/Com.Mauimazing.Clipboard)
[![CI](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/LICENSE)

Images on the clipboard for .NET MAUI. The clipboard that ships with .NET MAUI only holds text. `IRichClipboard` is one API to copy and paste images on Android, iOS, Mac Catalyst and Windows.
Learn more at [mauimazing.com/docs/plugins/clipboard](https://mauimazing.com/docs/plugins/clipboard).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Clipboard/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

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

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

`IRichClipboard.IsSupported` is `true` on all four platforms.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Clipboard/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that copies an image, pastes the image that is on the clipboard, and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Images](https://mauimazing.com/docs/plugins/clipboard/images), the formats, the paste prompts of Android and iOS, and the focus rule on Android
- [Installation](https://mauimazing.com/docs/plugins/clipboard/installation), the registration and the notes for each platform

## Installation

```shell
dotnet add package Com.Mauimazing.Clipboard
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Clipboard;

builder
    .UseMauiApp<App>()
    .UseMauimazingClipboard();
```

Android needs no changes to the manifest. The package adds the content provider through which other apps read a copied image.

## Usage

### Copy an image

Inject `IRichClipboard` and pass a stream with an encoded image, for example a PNG or JPEG file. The image goes onto the clipboard as PNG, so transparency survives:

```csharp
await using var photo = File.OpenRead(path);

await richClipboard.SetImageAsync(photo);
```

### Paste an image

`GetImageAsync` returns a stream with a PNG, or `null` when the clipboard has no image or the user doesn't allow the paste:

```csharp
await using var image = await richClipboard.GetImageAsync();

if (image is not null)
{
    using var png = new MemoryStream();
    await image.CopyToAsync(png);

    Preview.Source = ImageSource.FromStream(() => new MemoryStream(png.ToArray()));
}
```

### Enable your paste command

`HasImage` tells you whether there is an image to paste. Reading it doesn't count as a paste, so the system neither asks nor tells the user:

```csharp
public bool CanPasteImage => richClipboard.HasImage;
```

### Handle errors

`SetImageAsync` fails with an `InvalidDataException` when the stream doesn't hold an image. Both methods fail with a `RichClipboardException` when the system can't reach the clipboard or can't decode its image.

### Use it without dependency injection

`RichClipboard.Default` is the same instance that dependency injection resolves:

```csharp
await RichClipboard.Default.SetImageAsync(photo);
```

## Documentation

See [mauimazing.com/docs/plugins/clipboard](https://mauimazing.com/docs/plugins/clipboard) for the methods and types, and for what each platform does on a copy and on a paste.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.Clipboard.slnx
dotnet test --project tests/Mauimazing.Clipboard.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.Clipboard/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Clipboard/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/LICENSE).
