# Smart Buwaba AI — Jarvis for Windows 10

A WPF desktop assistant for Windows 10 with Smart Buwaba AI chat, voice output, microphone input, and an expanded set of safe local PC controls.

## Features
- Futuristic Smart Buwaba / Jarvis desktop interface.
- Text chat using the existing Smart Buwaba AI backend: `https://smart-buwaba-ai-theta.vercel.app/api/chat`.
- Speech output using Windows speech voices.
- Microphone listening using Windows Speech Recognition. Available language depends on the speech language installed in Windows.
- Opens Notepad, Calculator, File Explorer, Browser, Paint, Task Manager, Word, Excel, PowerPoint, Control Panel, System Information, Resource Monitor, On-Screen Keyboard, and Magnifier (where installed).
- Opens Downloads, Documents, Pictures, Music, Videos, Desktop, This PC, and Recycle Bin.
- Opens Wi-Fi, Bluetooth, Display, Sound, Personalization, Apps, Startup Apps, Windows Update, Privacy, Storage, Power, Date & Time, Language, Accessibility, and About settings.
- Volume up/down/mute, media play/pause/next/previous, screenshot shortcut, Windows Search, Start menu, show desktop, refresh, and lock PC.
- Quick commands are matched locally; other messages are sent to the configured AI backend.

## AI connection repair

The desktop client now displays the server's returned error details instead of a generic connection message. The backend route uses the documented `gpt-6-luna` model. The deployed Vercel project still needs a valid `OPENAI_API_KEY` environment variable; never put that key in this repository or in the desktop app.

## Requirements
- Windows 10.
- .NET Framework 4.8.
- Microphone and a supported Windows speech-recognition language for voice input.
- Internet connection for AI chat. The AI backend must remain deployed and configured with its server-side API key.

## Build locally
Install Visual Studio Build Tools with the .NET desktop build tools and .NET Framework 4.8 targeting pack. Open a Developer Command Prompt and run:

```bat
msbuild SmartBuwabaJarvis.csproj /p:Configuration=Release
```

The executable will be at `bin\Release\SmartBuwabaJarvis.exe`.

## Download a compiled Windows build
The GitHub Actions workflow builds the Windows executable whenever files in `windows-jarvis/` change. Open the latest workflow run and download the `Smart-Buwaba-Jarvis-Windows` artifact.

## Safety and limits
Jarvis uses a fixed set of approved Windows actions. It does not execute arbitrary PowerShell/CMD text, run commands returned by the AI, delete files, change security settings, access passwords or PINs, or automate financial transactions. Actions that could damage data or expose credentials are intentionally not provided.

## Current limitations
- This is an expanded first desktop build, not a fully autonomous operator.
- Some programs such as Word, Excel, or PowerPoint only open if installed.
- Voice recognition depends on the speech languages and microphone configured in Windows; Chichewa recognition is not guaranteed.
- AI replies require the existing Smart Buwaba backend and internet access.
