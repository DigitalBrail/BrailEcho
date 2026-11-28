# Contributing to Brail Echo

Thanks for your interest in Brail Echo!

## Development setup

- Windows 10 or Windows 11 (x64)
- .NET 10 SDK
- Visual Studio 2026 with .NET desktop development, or a compatible editor

## Workflow

1. Open or create an issue describing the bug or feature.
2. Create a focused branch, such as `feature/push-to-talk` or `fix/audio-device-selection`.
3. Keep changes modular and follow the existing MVVM and project boundaries.
4. Add or update tests where practical.
5. Run `dotnet build` and `dotnet test`.
6. Open a pull request with a clear summary, rationale, and test notes.

## Engineering rules

- Keep core features offline-first.
- Do not execute raw speech transcripts as shell commands.
- Route computer operations through validated action contracts and permission checks.
- Do not add telemetry, audio uploads, or cloud AI without explicit opt-in.
- Check third-party dependency and model licenses before distribution.
- Never commit credentials, API keys, signing certificates, or personal data.
