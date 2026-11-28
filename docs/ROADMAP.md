# Brail Echo implementation roadmap

## Working in the initial desktop foundation

- WPF navigation and branded overview.
- BYOK provider profiles with custom HTTPS endpoint and model.
- Windows DPAPI encryption for API keys.
- OpenAI Chat Completions-compatible chat client.
- Basic allow-listed local commands: calculator, Notepad, browser, time, date, help.
- Optional Windows speech output.
- Persistent AI chat history encrypted with Windows DPAPI, restored on startup, with a user-controlled clear action.
- Explicit start/stop speech input using an installed Windows speech recognizer; recognized text is placed in the composer for review before sending.
- Optional Windows speech output with a saved on/off preference.
- Automation Studio with locally saved, manually triggered sequences of allow-listed actions.

## Implemented distribution foundation

- Per-user Windows installer with custom application install path.
- Separate custom data path for settings, encrypted API keys, chat history, automation workflows, and plugin/cache/log directories.
- Uninstaller preserves user data by default and asks before deleting it.
- GitHub Actions builds and attaches the installer and portable ZIP to each release.

## Next implementation milestones

1. Dedicated offline speech model, configurable microphone selection, and push-to-talk capture.
2. Wake-word mode with a visible listening indicator and explicit privacy controls.
3. Structured intent/action registry with confirmation gates for sensitive operations.
4. User-configurable chat retention and multiple conversation sessions.
5. Automation Studio expansion: triggers, conditions, variables, schedules, and execution history.
6. Provider adapters for APIs with non-OpenAI request/response formats.
7. Plugin SDK, permission declarations, and isolated plugin execution.
8. Code signing, installer upgrade/migration flow, crash reporting opt-in, and release validation.

## Safety boundary

Never pass model output or raw speech transcripts to a shell. Every computer action must map to a registered operation with typed parameters, validation, and risk-based confirmation.
