# Security Policy

## Reporting a vulnerability

Please do not disclose exploitable security issues in public issues.

Use GitHub's private vulnerability reporting feature for this repository if it is enabled. Include the affected version or commit, impact, reproduction steps, and any relevant logs with secrets removed.

## Security design commitments

- Speech transcripts are untrusted input and must never be executed directly as shell commands.
- Actions must be registered, parameter-validated, permission-checked, and audited.
- Destructive or elevated actions require explicit confirmation/authorization.
- Microphone activity must be visible to the user.
- Audio must not be uploaded automatically.
- API keys and credentials must not be stored in plaintext or committed.
- Plugins must request least-privilege permissions and require user approval.
