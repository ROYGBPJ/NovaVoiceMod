# Nova Voice feature register

Statuses are evidence-based. "Implemented, pending verification" means code exists but a successful build and/or required functional test has not yet confirmed it.

## Stage 1 audio foundation

| Feature | Status | Verification required |
|---|---|---|
| WPF Windows desktop shell | Implemented, pending CI build | Successful Windows build and launch |
| Microphone enumeration | Implemented via NAudio MME, pending device test | Enumerate real devices on Windows 10/11 |
| Physical output enumeration | Implemented via NAudio MME, pending device test | Enumerate and select real outputs |
| Microphone-to-speaker monitoring | Implemented, pending audio test | Listen test and end-to-end latency measurement |
| Input gain | Implemented for signed 16-bit PCM, unit tests authored | Passing unit tests and clipping/listening test |
| Start/stop and refresh controls | Implemented, pending device lifecycle test | Disconnect/reconnect and repeated start/stop |
| Bounded audio buffering | Implemented, pending soak test | Long-run underrun/overrun measurement |

## Voice processing

| Feature | Status | Verification required |
|---|---|---|
| Real-time voice changing | Not implemented | Microphone capture → DSP → output, with latency measurement |
| Pitch controls | Not implemented | Stable pitch shift over documented range |
| Independent formant controls | Not implemented | Independent formant shift |
| Resonance / tone controls | Not implemented | Repeatable parameter response |
| Robot / demon / alien / radio effects | Not implemented | Preset and intelligibility tests |
| Effect chains | Not implemented | Multiple effects in deterministic order |
| Custom voice presets | Not implemented | Save/load round-trip and migration tests |

## Soundboard

| Feature | Status | Verification required |
|---|---|---|
| Soundboard playback and audio import | Not implemented | Playback during live mic processing; invalid-file tests |
| Hotkeys, loop, stop-all | Not implemented | Registration, conflict, and lifecycle tests |
| Categories, favorites, routing | Not implemented | Persistence, mixing, and clipping tests |

## Audio quality and virtual devices

| Feature | Status | Verification required |
|---|---|---|
| Noise suppression / noise gate | Not implemented | Noise sample evaluation and CPU/latency measurement |
| EQ, filters, compressor, limiter | Not implemented | Filter response and level-control tests |
| Feedback protection | Not implemented | Loopback and excessive-gain tests |
| Virtual microphone output | Not implemented | Driver licensing, install, interoperability, uninstall/recovery |
| Sample-rate / buffer settings | Fixed 44.1 kHz mono for first milestone | Format negotiation and glitch tests |

## Product and platform

| Feature | Status | Verification required |
|---|---|---|
| Local processing | Implemented for current monitor path, pending offline test | Confirm core path works without network |
| No subscription / no paid feature gates | Project requirement | Source and release audit |
| Windows 10 compatibility | Not verified | Clean install and functional test |
| Windows 11 compatibility | Not verified | Clean install and functional test |
| Preset import/export and settings persistence | Not implemented | Round-trip, malformed-input, restart tests |
| Accessibility and diagnostics | Basic status text only | Keyboard, scaling, contrast, recovery tests |

## Build and testing baseline

- Windows CI workflow: added; first run pending.
- Build: not yet verified successful.
- Automated tests: PCM gain tests authored; not yet run.
- Windows 10/11: not yet functionally tested.
- Audio latency and quality: not yet measured.
- Virtual microphone installation: not implemented or tested.
