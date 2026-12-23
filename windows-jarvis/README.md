# Smart Buwaba AI — Windows Jarvis prototype

A lightweight Windows desktop companion for Windows 10. This first milestone uses WPF/.NET Framework and Windows' installed speech-recognition and text-to-speech services; it has no camera requirement and no third-party runtime packages.

## Current prototype features
- Dark Smart Buwaba desktop interface.
- Text command input and voice-listening toggle.
- Text-to-speech replies.
- Allowlisted launch commands for Notepad, Calculator, File Explorer and the default browser.
- English voice grammar plus a few Chichewa command phrases.

## Requirements
- Windows 10.
- .NET Framework 4.8 Developer Pack / compatible Visual Studio Build Tools with WPF support.
- A microphone and a Windows speech-recognition language installed for voice input.

## Build
Open a Developer Command Prompt for Visual Studio in this folder and run:

```bat
msbuild SmartBuwabaJarvis.csproj /p:Configuration=Release
```

The executable is created at `bin\Release\SmartBuwabaJarvis.exe`.

## Safety and scope
This is an early, local prototype—not a full autonomous PC operator and not yet connected to a cloud AI model. It intentionally does not execute arbitrary shell commands, change security settings, send messages, submit payments, or access banking credentials. Future desktop actions should use an explicit allowlist and ask before destructive or external actions. Keep API keys out of the desktop source code; connect any AI service through a protected backend.

## Next milestones
1. Test the UI, microphone, and speech output on the target Windows 10 PC.
2. Add more safe, allowlisted window and keyboard/mouse actions with confirmation prompts.
3. Add a secure AI backend for open-ended conversation.
4. Package and test a Windows installer/executable.
