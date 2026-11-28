# Chat history

Brail Echo restores the most recent AI conversation when the application starts.

## Local storage

- Location: `%LOCALAPPDATA%\BrailStudio\BrailEcho\chat-history.bin`
- Format: JSON serialized in memory, encrypted on disk with Windows DPAPI using the current Windows user scope.
- Limit: the most recent 500 messages.
- API keys remain stored separately by the existing secret store.
- Local quick-action command output is not included in the AI conversation history.

## Clear conversation

Open **AI Assistant → Clear chat** and confirm. Brail Echo deletes the encrypted history file from this PC.

## Privacy notes

The conversation is stored locally and is not uploaded by the history store. When you use a cloud BYOK provider, messages are still sent to that provider as part of the chat request. Provider-side data handling is governed by that provider's terms and settings.

DPAPI protection is tied to the current Windows user. The history file is not intended to be portable between Windows accounts or PCs.
