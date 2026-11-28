# Brail Echo Windows installer

## Installation

The GitHub release includes two Windows x64 downloads:

- `BrailEcho-Setup-x64.exe`: guided per-user installer.
- `BrailEcho-win-x64.zip`: portable application without installation.

The setup wizard lets the user choose two independent locations:

1. **Application directory** — the executable and application binaries.
2. **Data directory** — settings, provider profiles, DPAPI-encrypted API keys, encrypted chat history, automation workflows, and plugin/cache/log directories.

The default data directory is `%LOCALAPPDATA%\BrailStudio\BrailEcho`. This is also the legacy data location, so existing default-path installations continue using the same data.

The installer writes the selected data directory to the current user's registry at `HKCU\Software\BrailStudio\BrailEcho\DataDirectory`. Brail Echo's storage services resolve their paths through `StoragePaths`.

The install is per-user and does not require administrator privileges. Start Menu shortcuts are created; a desktop shortcut is optional.

## Uninstall and data retention

Uninstall removes the application directory and shortcuts. It preserves the separate data directory by default. The uninstaller asks whether the user wants to permanently delete that folder, which includes API credentials and personal assistant data. Choosing to delete is destructive.

API credentials and chat history are protected with Windows DPAPI for the current Windows user. Copying this data to another Windows account may not make those secrets decryptable.

## Plugins

The installer creates a `plugins` directory under the selected data directory. This reserves a stable location for user-installed plugin packages and plugin-managed data. The plugin SDK and plugin execution system are still under development; the directory does not imply that third-party plugins are currently supported.
