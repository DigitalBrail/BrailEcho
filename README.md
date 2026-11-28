<div align="center">
  <img src="assets/Brail-Echo-Logo.png" alt="Brail Echo logo" width="260" />
  <h1>Brail Echo</h1>
  <p><strong>Your PC. Your Voice. Your Control.</strong></p>
  <p>An offline-first Windows voice assistant and automation platform by Brail Studio.</p>
</div>

---

## About

Brail Echo is a privacy-focused Windows desktop assistant designed to let you control your PC with voice commands, build automations, and optionally use local AI. Essential features are designed to work offline; cloud services are optional.

## Download the latest Windows release

**For normal installation, download Brail Echo only from the official [GitHub Releases](https://github.com/DigitalBrail/BrailEcho/releases/latest) page.**

Each successful push to `main` automatically starts the Brail Echo Release Bot. It builds a self-contained Windows x64 application, packages it as `BrailEcho-win-x64.zip`, generates a SHA-256 checksum, and publishes a versioned GitHub Release with generated release notes. The latest release is marked as the default download and includes the guided Windows installer, portable ZIP, and SHA-256 checksums.

1. Open [Latest Releases](https://github.com/DigitalBrail/BrailEcho/releases/latest).
2. Download `BrailEcho-Setup-x64.exe` for the guided installer, or `BrailEcho-win-x64.zip` for portable use.
3. In the installer, choose the application folder and a separate data folder for settings, encrypted API keys, chat history, workflows, plugins, caches, and logs. The installer creates Start Menu shortcuts and an optional desktop shortcut.

Pull requests and pushes to `develop` run build validation only; they do not publish releases. A release can also be started manually from **Actions → Brail Echo CI & Release → Run workflow** on the `main` branch.

## Product profiles

- **Basic:** offline voice commands, application launching, Windows controls, text-to-speech, command history.
- **Smart:** natural-language intent detection, context-aware conversations, optional local or online AI.
- **Pro:** workflow automation, triggers, conditions, plugins, and execution logs.

These are capability profiles, not paid editions.

## Technology

| Area | Technology |
| --- | --- |
| Language | C# |
| Desktop UI | WPF / MVVM |
| Target | Windows 10 and Windows 11, x64 |
| Framework | .NET 10 LTS |
| Data | SQLite |
| Offline speech | Windows Speech Recognition engine (local language pack) |
| Text-to-speech | Windows SAPI / local voices |
| Tests | xUnit |
| CI | GitHub Actions |

## Repository layout

```text
BrailEcho/
├── src/
│   ├── BrailEcho.App/
│   ├── BrailEcho.Core/
│   ├── BrailEcho.Audio/
│   ├── BrailEcho.Intelligence/
│   ├── BrailEcho.Execution/
│   ├── BrailEcho.Automation/
│   ├── BrailEcho.Plugins/
│   └── BrailEcho.Data/
├── tests/
├── assets/
├── docs/
├── installer/
└── .github/workflows/
```

## Getting started

### Requirements

- Windows 10/11, 64-bit
- .NET 10 SDK
- Visual Studio 2026 with the .NET desktop development workload, or the .NET CLI

### Build

```powershell
dotnet restore
dotnet build src/BrailEcho.App/BrailEcho.App.csproj -c Release
dotnet run --project src/BrailEcho.App/BrailEcho.App.csproj
```

The v0.2.0 development branch adds separate DPAPI-encrypted conversations, hold-to-talk mouse/Space controls, and an explicitly opt-in “Brail Echo” wake-word monitor. Voice recognition uses the locally installed Windows speech recognition engine and language pack; it does not stream audio to a cloud service. Wake-word mode keeps the microphone active while enabled and is visibly indicated in the assistant. Vosk/Sherpa-ONNX model packaging, advanced action planning, scheduled automation triggers, and plugin execution remain future work.

## Security principles

- Never execute raw speech transcripts as CMD or PowerShell.
- Route requests through validated, registered actions.
- Require confirmation for sensitive and destructive operations.
- Make listening state visible; never record secretly.
- Keep cloud processing opt-in and API credentials out of source control.

See [docs/BUILD-WINDOWS.md](docs/BUILD-WINDOWS.md) for Windows build instructions, [docs/BYOK.md](docs/BYOK.md) for API-key setup, [docs/CHAT-HISTORY.md](docs/CHAT-HISTORY.md) for local conversation storage, [docs/VOICE.md](docs/VOICE.md) for push-to-talk and wake-word setup, [docs/BRAND-IDENTITY.md](docs/BRAND-IDENTITY.md) for the official visual identity, [docs/AUTOMATION.md](docs/AUTOMATION.md) for workflow usage, [docs/ROADMAP.md](docs/ROADMAP.md) for planned milestones, and [SECURITY.md](SECURITY.md) for reporting guidance.

## Roadmap

1. Desktop foundation and BYOK AI chat (in progress).
2. Basic voice: local Windows recognition, push-to-talk, wake word, TTS, core commands.
3. Wake word, aliases, privacy controls, installer, and tests.
4. Smart assistant: intent interpretation and optional local AI.
5. Automation Studio: workflows, triggers, conditions, and logs.
6. Plugin system: extension contracts and permission management.
7. Stable release: security, compatibility, performance, and installer testing.

## Contributing

Contributions are welcome. Please open an issue before large changes and submit changes through focused pull requests. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

No open-source license has been selected yet. Until a license is added, the repository's contents remain subject to applicable copyright law; do not assume they are licensed for reuse.
