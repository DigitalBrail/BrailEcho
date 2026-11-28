# Build Brail Echo on Windows

## Requirements

- Windows 10 or Windows 11, 64-bit
- .NET 10 SDK
- Visual Studio 2026 with the **.NET desktop development** workload (optional if using the CLI)

## Run from source

Open PowerShell in the repository root:

```powershell
dotnet restore src/BrailEcho.App/BrailEcho.App.csproj
dotnet build src/BrailEcho.App/BrailEcho.App.csproj --configuration Release
dotnet run --project src/BrailEcho.App/BrailEcho.App.csproj
```

## Create a self-contained Windows x64 build

```powershell
dotnet publish src/BrailEcho.App/BrailEcho.App.csproj `
  --configuration Release `
  --runtime win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o artifacts/BrailEcho-win-x64
```

Run `artifacts\BrailEcho-win-x64\BrailEcho.exe`. A self-contained build includes the .NET runtime and does not require the .NET Desktop Runtime to be separately installed.

## GitHub Actions build

Every push to `main` runs the Brail Echo Release Bot after build validation. The bot publishes a versioned GitHub Release containing `BrailEcho-win-x64.zip`, a SHA-256 checksum file, and generated release notes. Download the application from [GitHub Releases](https://github.com/DigitalBrail/BrailEcho/releases/latest); no Actions artifact download is needed. Pushes to `develop` and pull requests run build validation only. You can also start a release manually from **Actions → Brail Echo CI & Release → Run workflow** on the `main` branch.

## Notes

- The app currently targets Windows x64.
- API keys are encrypted for the current Windows user and cannot be transferred by copying the settings folder to another Windows account.
- Speech input uses an installed Windows speech recognizer. Available languages and offline capability depend on the recognizers and language packs installed in Windows; a bundled offline speech model is a later milestone.
