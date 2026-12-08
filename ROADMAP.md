# Nova Voice roadmap

## Stage 0 — Project foundation
- [x] Create WPF/.NET solution and first application shell.
- [x] Add initial NAudio dependency and dependency-policy record.
- [x] Add Windows CI build/test workflow.
- [ ] Confirm first Windows CI build and tests pass.
- [ ] Complete dependency/transitive-license review.
- [ ] Record Windows 10/11 support matrix.

## Stage 1 — First working audio path
- [x] Enumerate microphone and physical output devices through Windows MME.
- [x] Implement microphone capture and selected-output playback.
- [x] Add input gain, mute-by-stop, and explicit start/stop controls.
- [x] Add bounded buffering and device refresh UI.
- [ ] Verify real devices and repeated start/stop on Windows.
- [ ] Measure end-to-end latency and detect glitches.
- [ ] Verify disconnect/reconnect recovery.

**Milestone:** reliable microphone monitoring with measured latency. Code exists; milestone is not yet accepted until Windows CI and hardware tests pass.

## Stage 2 — First voice effects
- [ ] Add pitch shift.
- [ ] Add independent formant processing.
- [ ] Add effect-chain architecture.
- [ ] Implement robot, radio, and alien presets.
- [ ] Save/load custom presets.
- [ ] Add audio-fixture tests and listening evaluation.

## Stage 3 — Soundboard and audio quality
- [ ] Import supported audio formats.
- [ ] Add multi-sound playback, hotkeys, categories, looping, stop-all.
- [ ] Add EQ, filters, gate, compressor, limiter, feedback protection.
- [ ] Evaluate and integrate noise suppression.

## Stage 4 — Virtual microphone
- [ ] Compare legal, maintained virtual audio driver options.
- [ ] Document signing, admin, installation, uninstall, and recovery.
- [ ] Implement virtual output adapter.
- [ ] Test with conferencing, games, and streaming apps.

## Stage 5 — Release readiness
- [ ] Verify clean installation on Windows 10 and 11.
- [ ] Test performance, latency, CPU/memory, and long-running stability.
- [ ] Complete accessibility and error diagnostics.
- [ ] Publish dependency notices and license files.
- [ ] Produce reproducible release builds and checksums.

## Current blockers
- First CI result and physical audio hardware validation are pending.
- The first monitor path uses Windows MME and fixed 44.1 kHz, 16-bit mono PCM; device/format coverage is limited.
- Pitch/formant DSP, soundboard, noise reduction, presets, and virtual microphone are not implemented.
- Virtual microphone driver choice and dependency license review remain unresolved.
- The old extracted installer directory is being removed from the working branch; prior Git history is not rewritten by this change.
