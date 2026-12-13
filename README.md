# Haytrix Screen Saver

<img width="1176" height="732" alt="image" src="https://github.com/user-attachments/assets/331d2da1-fc4c-4b82-9e7d-9ee007b7d2f9" />

A Matrix-style screensaver built with .NET 10 WinForms + WebView2. Features falling characters from the Armenian alphabet instead of the classic Japanese katakana.

## Requirements

- Windows 10/11, 64-bit
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) (usually already installed)

## Installation

Download from [Releases](https://github.com/PeterTim/Haytrix/releases):

- **`Haytrix-<version>-setup.exe`**: run it. At the end it opens Screen Saver Settings with Haytrix selected.
- **`Haytrix-<version>-win-x64.zip`**: copy `Haytrix.scr` to `C:\Windows\System32` (needs administrator rights), then right-click it → **Install**.

The files are not code-signed, so Windows SmartScreen may show a warning: choose **More info** → **Run anyway**. To check a download, compare `Get-FileHash <file>` with `SHA256SUMS.txt` from the release.

## Uninstall

Installed with setup: **Settings → Apps → Haytrix Screen Saver → Uninstall**.

Installed from the zip, in an administrator PowerShell:

```powershell
Remove-Item C:\Windows\System32\Haytrix.scr -Force
Remove-Item $env:TEMP\HaytrixWebView2 -Recurse -Force
```

## Build

Needs the [.NET SDK 10+](https://dotnet.microsoft.com/download).

```powershell
.\Scripts\build.ps1
```

The version comes from `<Version>` in `src\Haytrix.csproj`; pass `-Version 1.2.3` to override it. The screensaver, zip, installer and checksums are written to `.build\release\`. The script downloads the Inno Setup compiler from NuGet on first run.

To build and install in one step, run `.\Scripts\install.ps1` as administrator.

### Release

Pushing a `v*` tag builds the same files on GitHub Actions and publishes them as a release:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

## License

[MIT](LICENSE)
