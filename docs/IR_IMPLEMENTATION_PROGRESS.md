# Impulse Response implementation progress

Updated: 2026-12-12

## Completed on this branch

- Created `feature/impulse-response` from `feature/pedal-color-coding` commit `a87581f475ae19cab9fafa763db3b7f5c1e2871e`.
- Added architecture and engine contract/test-plan documents.
- Added platform-neutral Core models for IR audio format, inspection result and library asset metadata.
- Added a non-destructive RIFF/WAVE container inspector.
- Added xUnit tests for supported PCM 16/24-bit and IEEE float 32-bit headers, mono/stereo metadata, invalid RIFF and truncated chunks.
- Extended Windows CI push branch filters to include `feature/impulse-response`.

## Exact current capability

The WAV inspector reads container metadata only. It does not decode samples, calculate actual peak/DC values, resample, trim, normalize, or perform convolution. `PeakEstimate` is nullable and remains unavailable until a sample decoder exists.

Supported header combinations at this stage:
- PCM integer 16-bit
- PCM integer 24-bit
- IEEE float 32-bit
- Mono or stereo
- Sample rates from 8 kHz through 192 kHz

Unsupported or not yet implemented:
- WAVE_FORMAT_EXTENSIBLE
- compressed WAV encodings
- actual sample decoding and sample-value validation
- file hashing and durable library indexing
- native DSP, audio device I/O and real-time processing
- WPF UI and GT-1 USB integration

## Validation status

- Source and test files were committed to GitHub.
- No local Windows build was run in this environment.
- GitHub Actions currently reports no workflow run for the branch commit queried after enabling the branch push filter. Therefore build/test status is **not verified**; do not describe this stage as CI-green.
- No live audio or GT-1 hardware test has been performed.

## Next implementation steps

1. Add tests for malformed RIFF size, chunk padding, missing fmt/data chunks, invalid block alignment, unsupported channel count and sample-rate boundaries.
2. Harden RIFF chunk traversal and integer-overflow handling.
3. Add sample decoder behind a bounded-memory API; compute peak, DC offset and finite-sample checks.
4. Add SHA-256 fingerprinting and versioned sidecar metadata.
5. Prototype offline convolution with deterministic reference tests.
