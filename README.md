# Mauimazing.Clipboard

[![CI](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Clipboard/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.Clipboard.svg)](https://www.nuget.org/packages/Mauimazing.Clipboard)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/LICENSE)

Images, files and HTML on the clipboard for .NET MAUI. The clipboard that ships with .NET MAUI only holds text. `IRichClipboard` is one API to copy and paste everything else on Android, iOS, Mac Catalyst and Windows.

## Features

- **One API for every platform.** Shared code uses `IRichClipboard` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the platform has a clipboard that the plugin can use.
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
    public bool ShowPasteButton => richClipboard.IsSupported;
}
```

If you don't use dependency injection, use the static `RichClipboard.Default` instead.

## Platform support

| Platform     | Minimum version | System clipboard                                  |
| ------------ | --------------- | ------------------------------------------------- |
| Android      | API 21          | `ClipboardManager`                                |
| iOS          | 15.0            | `UIPasteboard`                                    |
| Mac Catalyst | 15.0            | `UIPasteboard`                                    |
| Windows      | 10.0.17763.0    | `Windows.ApplicationModel.DataTransfer.Clipboard` |

`IRichClipboard.IsSupported` is `true` on all four platforms.

## Sample app

The [`samples`](https://github.com/mauimazing/Mauimazing.Clipboard/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that uses the plugin and shows what it detects on your device. Clone the repository and run it to try the plugin before you add it to your own app:

```shell
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-android
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-ios
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-maccatalyst
```

The [sample README](https://github.com/mauimazing/Mauimazing.Clipboard/blob/main/samples/README.md) explains how to run it on Windows.

## Roadmap

- [ ] Copy and paste images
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
