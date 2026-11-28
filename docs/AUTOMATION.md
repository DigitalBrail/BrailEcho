# Automation Studio

The initial Automation Studio lets users save and manually run local workflows.

## Create a workflow

1. Open **Automation Studio**.
2. Give the workflow a name.
3. Choose a registered action and add it to the sequence.
4. Add more actions as needed.
5. Save the workflow.
6. Select it later and choose **Run workflow**.

## Initial registered actions

- Open Calculator
- Open Notepad
- Open the default browser

Workflows are stored locally in `%LOCALAPPDATA%\BrailStudio\BrailEcho\automations.json`.

## Security

Workflow files contain action identifiers, not shell commands. The runner maps each identifier to a fixed, registered operation. It does not evaluate arbitrary text, PowerShell, CMD, or model-generated code.

## Planned expansion

- Scheduled and event-based triggers
- Conditions and variables
- User confirmation for higher-risk actions
- Run history, cancellation, and failure recovery
- More registered Windows actions
