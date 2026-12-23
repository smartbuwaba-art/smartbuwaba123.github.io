# Smart Buwaba AI — Jarvis for Windows 10

A lightweight WPF desktop assistant designed for Windows 10 PCs without requiring a camera.

## Features in this build
- Futuristic Smart Buwaba / Jarvis desktop interface.
- Text chat connected to the existing Smart Buwaba secure AI backend:
  `https://smart-buwaba-ai-theta.vercel.app/api/chat`
- Text-to-speech replies using Windows speech voices.
- Microphone listening using Windows Speech Recognition (Dictation Grammar).
- Safe, allowlisted local commands:
  - Open Notepad, Calculator, File Explorer, Browser, Windows Settings, Paint, Task Manager, Downloads.
  - Show desktop.
  - Lock the Windows session.
- AI chat history kept in memory only while the app is running.

## Requirements
- Windows 10.
- .NET Framework 4.8.
- Microphone and a Windows speech-recognition language installed for voice input.
- Internet connection for AI chat. The AI backend must remain deployed and configured with its server-side API key.

## Build locally
Install Visual Studio Build Tools with the .NET desktop build tools and .NET Framework 4.8 targeting pack. Open a Developer Command Prompt and run:

```bat
msbuild SmartBuwabaJarvis.csproj /p:Configuration=Release
```

The executable will be at `bin\Release\SmartBuwabaJarvis.exe`.

## Download a compiled Windows build
This repository includes a GitHub Actions workflow at `.github/workflows/build-windows-jarvis.yml`. Each push to this folder starts a Windows build. When it finishes, open the workflow run's **Artifacts** section and download `Smart-Buwaba-Jarvis-Windows`.

## Voice notes
The voice recognizer uses the Windows speech-recognition language installed on the PC. If voice recognition does not start, check Windows Settings > Time & Language > Speech and microphone privacy/permissions. Text chat still works without a microphone.

## Safety
Jarvis does not run arbitrary PowerShell/CMD text, execute unknown downloads, modify security settings, or automate bank transactions. PC commands are intentionally allowlisted. Sensitive or destructive actions should require clear confirmation and must not expose passwords, PINs, or banking credentials.

## Current limitations
- This is a first Windows desktop build, not a fully autonomous operator.
- The app can launch approved tools and perform a small set of safe desktop actions; unrestricted mouse/keyboard control is not enabled.
- AI replies require the existing Smart Buwaba backend and internet access.
- The executable must be built on Windows by the included GitHub Actions workflow or Visual Studio; this source repository itself is not a precompiled installer.
