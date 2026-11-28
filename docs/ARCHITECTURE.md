# Architecture

Brail Echo is organized as independent modules so speech, intelligence, automation, and Windows execution can evolve without coupling.

## Planned module boundaries

- **BrailEcho.App:** WPF presentation layer and MVVM view models.
- **BrailEcho.Core:** shared contracts, models, events, and command abstractions.
- **BrailEcho.Audio:** microphone selection, push-to-talk, wake-word detection, speech recognition, and speech output.
- **BrailEcho.Intelligence:** intent parsing, conversation context, action planning, and optional local model adapters.
- **BrailEcho.Execution:** registered Windows actions, validation, permissions, confirmation, and safety policy.
- **BrailEcho.Automation:** workflow definitions, triggers, conditions, variables, scheduler, and execution history.
- **BrailEcho.Plugins:** extension contracts, plugin metadata, and permission declarations.
- **BrailEcho.Data:** SQLite persistence, settings, and history.

## Request processing

1. Capture audio only after an explicit push-to-talk or configured wake-word trigger.
2. Transcribe locally where possible.
3. Convert text into a structured intent and parameters.
4. Build a proposed action plan.
5. Validate action identifiers, parameters, permissions, and risk.
6. Ask for confirmation when required.
7. Execute through the action registry, never by evaluating raw transcripts as shell code.
8. Return a visual/spoken result and record only according to the user's history settings.

## Implementation status

The current repository contains the initial WPF application shell and build workflow. The modules above are architectural targets; they are not all implemented yet.
