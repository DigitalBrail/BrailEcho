# Voice input and wake word

Brail Echo v0.2.0 uses the speech recognition engine and language packs installed in Windows. Speech-to-text is processed on the PC by the Windows recognizer; Brail Echo does not upload microphone audio to its BYOK chat provider.

## Push-to-talk

1. Open Settings.
2. Enable **Push-to-talk**.
3. Open AI Assistant.
4. Hold the microphone button with the mouse, or focus the button and hold Space while speaking.
5. Release to stop capture. The recognized text is placed in the prompt box for review; it is not sent automatically.

## Wake word

Wake-word detection is optional and disabled by default.

1. Open Settings.
2. Enable **Wake word: Brail Echo**.
3. The assistant arms the local Windows recognizer and shows **WAKE WORD ARMED**.
4. Say “Brail Echo” to start a dictation session.
5. Turn the setting off to stop background wake-word monitoring.

Wake-word mode necessarily keeps the microphone active while enabled. The listening state is shown in the assistant, and the setting can be disabled at any time. Recognition availability and accuracy depend on the Windows speech language installed on the device.

## Troubleshooting

- If no recognizer is listed, install a speech language under Windows Settings → Time & language → Language & region, including its speech capability where available.
- Check Windows microphone privacy permissions and the selected default input device.
- If the wake phrase is not detected reliably, use push-to-talk instead.
- The v0.2.0 implementation uses the Windows local recognizer. Bundled Vosk/Sherpa-ONNX model downloads and per-model management are future work.
