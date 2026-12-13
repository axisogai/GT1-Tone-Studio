# Impulse Response module — technical architecture

Status: approved planning baseline; no audio engine or device I/O implementation is claimed yet.
Branch: `feature/impulse-response`
Base: `a87581f475ae19cab9fafa763db3b7f5c1e2871e` (`feature/pedal-color-coding`)

## Product decisions

- Scope: both GT-1-connected processing and standalone application processing.
- IR sources: user-imported WAV files and a bundled, redistribution-cleared starter library.
- Delivery order: Windows first; Android after the shared DSP core is stable.
- The IR engine runs on the host computer/mobile device. It does not load IRs into the GT-1 and does not write or alter GT-1 presets.
- Preset association is stored in a GT1 Tone Studio sidecar/profile, not in the original TSL file.

## Existing application constraints

- Desktop shell is WPF on `.NET 10.0-windows`.
- Core project targets `.NET 10.0`; the app references Core indirectly through existing projects.
- There is currently no dedicated audio-device or native DSP project in the solution.
- The current TSL path is not a verified semantic preset editor. IR work must not assume it can safely inject metadata into TSL.
- Keep this feature on its own branch; do not merge to `main` or fold it into PR #1 without explicit approval.

## High-level architecture

```text
WPF UI / ViewModels
        |
Application services (.NET)
        |---- IR library and sidecar profiles
        |---- device/session orchestration
        |
Stable native interop boundary
        |
Native DSP engine (C++)
        |---- WAV decode/validation
        |---- resampling and channel adaptation
        |---- real-time convolution
        |---- gain / bypass / meters
        |
Windows audio backend (first) / Android Oboe backend (later)
```

The native engine must not depend on WPF, ViewModels, preset parsing, or UI-thread callbacks. The .NET layer owns user-facing orchestration and persistent metadata. The native audio callback owns only bounded, real-time-safe processing.

## Operating modes

### GT-1 connected

Guitar -> GT-1 effects chain -> USB audio input -> host IR convolution -> host audio output.

The IR is necessarily after the complete signal delivered by the GT-1. The app cannot insert it between internal GT-1 effects. The user must be warned about double cabinet simulation if the selected GT-1 patch already includes an amp/cabinet sound.

The exact GT-1 USB input/output capabilities, driver behavior, channel mapping, and simultaneous duplex operation must be verified on Windows before this mode is declared supported.

### Standalone

Audio interface input -> host effects/amp chain -> IR convolution -> post-IR effects (if implemented) -> audio output.

The standalone mode can place the IR as a node in the host signal graph. In the first release, if the application does not yet host a complete amp/effects chain, standalone mode may initially be a clean input-to-IR processor; do not imply that the current GT-1 editor effects catalog is already an audio DSP implementation.

## Proposed projects and boundaries

- `GT1.Editor.Core/Audio`: platform-neutral value objects and contracts.
- `GT1.Editor.Core/ImpulseResponses`: IR metadata, validation outcomes, library and sidecar-profile models.
- `GT1.Editor.Audio`: .NET orchestration for device enumeration, sessions and routing.
- `GT1.Editor.Audio.Native`: C++ engine and stable C ABI (or equivalent narrow interop surface).
- `GT1.Editor.App`: WPF views and ViewModels only.
- Tests: deterministic DSP tests, file validation tests, lifecycle tests and Windows integration tests.

Do not create all projects blindly before the native engine and backend selection spike. Add them incrementally when each boundary has an executable test.

## DSP and file behavior

- Decode supported WAV PCM 16-bit, PCM 24-bit and IEEE float 32-bit into an internal float representation.
- Support mono and stereo IRs; define explicit mono-to-stereo and stereo routing rules rather than silently guessing.
- Resample IRs to the active engine rate with a documented quality policy.
- Validate sample rate, channel count, frame count, duration, finite samples, peak and file size.
- Keep imported originals unchanged. Any converted/trimmed/normalized working representation is derived cache data and reproducible.
- Initial controls: IR enable/bypass, input gain, output gain, wet/dry comparison, selected IR, favorite and A/B.
- Never normalize or trim user IRs destructively. Optional normalization/trim must be explicit and non-destructive.
- Avoid memory allocation, file I/O, locks with unbounded waits, logging, UI dispatch and IR decoding inside the real-time audio callback.
- Prepare new IR state off the audio thread and swap it safely at a callback boundary; retire old resources off-thread.
- Define maximum accepted IR duration and memory budget before shipping. Reject or warn on oversized files instead of exhausting memory.

## Engine technology decision

Evaluate JUCE convolution/audio facilities against a smaller permissively licensed native DSP approach. Keep the application-facing engine contract independent of the chosen framework.

No third-party engine is approved for distribution yet. Before choosing JUCE, verify the exact current licensing terms, distribution model, attribution obligations and whether a commercial licence is required for the intended product. Record the decision and legal review in this branch before adding dependencies.

## Platform plan

1. Windows: device enumeration and full-duplex streaming using a backend abstraction. Evaluate WASAPI shared/exclusive behavior and ASIO only where a compatible driver is installed.
2. Android: reuse the C++ DSP core; implement a separate Oboe backend and Android application shell. Bluetooth is not a target for low-latency live guitar monitoring.
3. Do not promise a fixed latency. Measure input-to-output round-trip latency on actual hardware and report configured buffer/sample rate separately from measured latency.

## Data and preset association

- Maintain a versioned sidecar profile keyed by a stable preset identity (initially file hash plus normalized path/name fallback).
- Store IR asset ID or stable library URI, input/output gain, bypass and routing mode.
- Do not modify source TSL files, preset bytes, or GT-1 memory.
- If an IR file is missing or its hash changed, surface a broken/moved asset state; never silently substitute another IR.
- Bundled IRs require explicit redistribution permission and recorded provenance/licence. No internet-sourced IR is bundled without clearance.

## Reliability and safety

- Device disconnect/reconnect must not crash the app or leave audio callbacks referencing freed memory.
- Stop and dispose sessions deterministically.
- Detect clipping and non-finite output; provide a safe output ceiling/limiter policy only if designed and tested (do not hide clipping by silently changing user gain).
- Expose engine state, active device, sample rate, buffer size, channel layout and measured latency.
- No hardware preset write/load operations are part of this feature.

## Milestones and acceptance gates

1. **Contract and spike:** decide backend/engine candidates; write native ABI and IR model; no live audio required.
2. **Offline DSP prototype:** load WAV, convolve deterministic test signals, compare against a trusted reference, test mono/stereo, resampling and malformed files.
3. **Windows streaming:** enumerate devices, duplex capture/playback, safe start/stop/disconnect and latency measurement.
4. **WPF integration:** IR browser, import/validation, bypass, gain, A/B and sidecar association.
5. **GT-1 verification:** user-approved test of USB capture/playback and real-time monitoring; no writes to GT-1.
6. **Standalone chain:** establish the host signal graph and IR node placement.
7. **Android port:** Oboe backend, device compatibility matrix and latency testing.

No manual hardware test is required during documentation or offline DSP work. The first user test gate is the Windows live-audio prototype.

## Initial performance test matrix

- Sample rates: 44.1 kHz and 48 kHz.
- Buffers: 64, 128, 256 and 512 samples where supported.
- IRs: short, medium and maximum supported duration; mono and stereo.
- Tests: impulse identity, silence, impulse response alignment, gain accuracy, bypass null/comparison, clipping, resampling, repeated IR swaps, start/stop cycles and device disconnect.
- Report underruns/dropouts and measured round-trip latency; do not infer round-trip latency from buffer size alone.
