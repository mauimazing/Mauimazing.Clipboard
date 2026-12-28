# Mauimazing.Clipboard sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows how to use Mauimazing.Clipboard and what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Clipboard support:** whether the platform has a clipboard that the plugin can use (`IRichClipboard.IsSupported`), with a short note on the clipboard of the platform.
- **Images:** **Copy** puts a sample image on the clipboard with `SetImageAsync`, **Check** reads `HasImage`, and **Paste** shows the image that is on the clipboard with `GetImageAsync`. To see both directions, paste the sample image in another app, and copy an image in another app before you tap Paste.
- **API:** the calls the app makes and what they return on this device: the injected `IRichClipboard`, the static `RichClipboard.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in these files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.Clipboard.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingClipboard()` |
| [`MainViewModel.cs`](Mauimazing.Clipboard.Sample/MainViewModel.cs) | Gets `IRichClipboard` injected, copies the sample image and pastes the image on the clipboard |
| [`App.xaml.cs`](Mauimazing.Clipboard.Sample/App.xaml.cs) | Reads `HasImage` again when the window becomes active, so the value is right when you come back from another app |
| [`MainActivity.cs`](Mauimazing.Clipboard.Sample/Platforms/Android/MainActivity.cs) | Does the same in `OnWindowFocusChanged`, because Android only shows the clipboard to a window that has the focus |

The sample image is [`Resources/Raw/sample.png`](Mauimazing.Clipboard.Sample/Resources/Raw/sample.png). Its corners are transparent, so you can see that transparency survives a copy and a paste.

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

## Run it

Run these commands from the repository root. You can also open `Mauimazing.Clipboard.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.Clipboard.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.Clipboard.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.Clipboard.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS Simulator: Paste finds no image although `HasImage` is `true`.** iOS asks the user before an app pastes what another app copied. Some simulators can't show that question and refuse the paste instead (seen with iOS 27.0). That includes what you copied on the Mac, which the simulator takes over into its pasteboard. An image that the sample copied itself always pastes. On an iPhone, iOS asks and the paste works.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.Clipboard
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
