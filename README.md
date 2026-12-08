# Nova Voice

Nova Voice is an independent, free Windows 10/11 voice changer project. It is intended to run locally without a mandatory account, cloud service, API key, or subscription.

## Current implementation

The first application milestone is a WPF desktop shell with:
- Microphone and physical output device selection (Windows MME endpoints).
- Live microphone monitoring to the selected output.
- Input gain control and explicit start/stop.
- A bounded audio buffer and basic PCM gain processing.
- Windows CI build and unit tests for the PCM gain utility.

**Important:** this is an early audio-monitoring foundation, not yet a voice changer. Pitch/formant effects, soundboard, noise reduction, effect presets, and virtual microphone output are not implemented. Use headphones to avoid acoustic feedback.

## Requirements

- Windows 10 or Windows 11.
- .NET 8 SDK (or the matching .NET 8 desktop runtime to run a built app).
- A microphone and physical output device visible to Windows MME.

## Build

```powershell
dotnet restore .\NovaVoice.sln
dotnet build .\NovaVoice.sln -c Release
dotnet test .\NovaVoice.sln -c Release
dotnet run --project .\NovaVoice.App\NovaVoice.App.csproj
```

## Repository structure

- `NovaVoice.App/` — WPF UI and NAudio-backed microphone monitor.
- `NovaVoice.Tests/` — unit tests for PCM gain handling.
- `docs/ARCHITECTURE.md` — planned modular architecture.
- `docs/FEATURES.md` — feature status and verification requirements.
- `docs/DEPENDENCIES.md` — dependency and clean-room policy.
- `.github/workflows/windows-ci.yml` — Windows build/test workflow.

## Clean-room policy

Nova Voice must not copy or redistribute proprietary Voicemod binaries, drivers, graphics, code, or preset data. The existing extracted installer directory is excluded from this implementation and should be removed from the repository before public distribution. Removing it from the current branch does not erase it from earlier Git history.
