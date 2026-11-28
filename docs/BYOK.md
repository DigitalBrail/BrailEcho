# Bring Your Own Key (BYOK)

Brail Echo supports user-supplied API credentials through configurable OpenAI Chat Completions-compatible endpoints.

## Configure a provider

1. Open **API Providers** in the desktop app.
2. Enter a display name, HTTPS base URL, model identifier, and API key.
3. Use **Test connection** to validate the endpoint, model, and key (this sends a small test request and may incur provider usage charges).
4. Save the provider.
5. Select it and choose **Use selected provider**.
6. Open AI Assistant and send a message.

The default endpoint is `https://api.openai.com/v1`. Custom OpenAI-compatible services can be configured by entering their base URL and model ID. The client appends `/chat/completions` unless that path is already present.

## Credential protection

- API keys are encrypted with Windows DPAPI using `DataProtectionScope.CurrentUser`.
- Encrypted credential files are stored under `%LOCALAPPDATA%\BrailStudio\BrailEcho\secrets`.
- Provider names, model IDs, and endpoint URLs are stored separately in `settings.json`; the API key itself is not written there.
- Credentials are tied to the Windows user profile that saved them.
- Do not commit API keys, decrypted credential files, or local settings to source control.

## Compatibility

The initial BYOK client uses the OpenAI Chat Completions request/response shape and bearer-token authentication. Providers requiring different authentication headers, request formats, or response parsing need a dedicated adapter and are not yet supported.

## Network behavior

AI requests are sent to the endpoint configured by the user. The app does not silently upload prompts to a default provider. Built-in local commands run without an API key.
