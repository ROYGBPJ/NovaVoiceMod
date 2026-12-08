# Dependency and clean-room policy

## Initial application dependencies

- **NAudio 2.2.1** — NuGet package used for Windows audio capture, playback, and MME device enumeration. Verify the exact package license and transitive dependency notices before distributing a release.
- **.NET 8 WPF** — Windows desktop framework supplied by the .NET SDK/runtime.
- **xUnit 2.9.2** and **Microsoft.NET.Test.Sdk 17.12.0** — test-only dependencies.

This inventory is a starting record, not a completed legal review. Before publishing binaries, verify package metadata, transitive licenses, runtime requirements, and include required notices.

## Clean-room rules

- Do not copy or redistribute Voicemod executables, DLLs, drivers, installer assets, source, or preset data.
- Do not load, install, or depend on Voicemod's virtual audio driver.
- Implement Nova Voice behavior independently and document every third-party dependency.
- Keep any third-party analysis artifacts out of application source and release packages.

## Current audio implementation limits

The first milestone uses NAudio's Windows MME APIs and fixed 44.1 kHz, 16-bit mono PCM. Device availability and supported formats vary by machine. The application currently monitors microphone audio to a selected physical output; it does not expose a virtual microphone.
