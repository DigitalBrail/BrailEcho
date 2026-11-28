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

Every push to `main` or `develop` builds the application. Pushes and manual workflow runs also publish a self-contained Windows x64 artifact named `BrailEcho-win-x64`. Open the repository's **Actions → Build → workflow run → Artifacts** to download it. Pull requests run the build validation but do not publish downloadable artifacts.

## Notes

- The app currently targets Windows x64.
- API keys are encrypted for the current Windows user and cannot be transferred by copying the settings folder to another Windows account.
- Speech input uses an installed Windows speech recognizer. Available languages and offline capability depend on the recognizers and language packs installed in Windows; a bundled offline speech model is a later milestone.
