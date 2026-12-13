# Impulse Response implementation progress

Updated: 2026-12-13

## Completed on this branch

- Created `feature/impulse-response` from `feature/pedal-color-coding`; this work remains isolated from `main`.
- Added architecture and engine contract/test-plan documents.
- Added platform-neutral Core models for IR audio format, inspection result and library asset metadata.
- Added a non-destructive RIFF/WAVE metadata inspector.
- Hardened RIFF traversal: declared container bounds, incomplete chunk headers, chunk payload/padding bounds, duplicate `fmt `/`data` chunks, byte-rate consistency and frame alignment are validated.
- Added tests for supported PCM 16/24-bit and IEEE float 32-bit, mono/stereo, sample-rate boundaries, malformed RIFF size, truncated chunks, invalid byte rate/alignment, unsupported channel count and non-seekable streams.
- Windows CI branch filter includes `feature/impulse-response`.

## Exact current capability

The WAV inspector reads container metadata only. It does not decode samples, calculate actual peak/DC values, resample, trim, normalize, or perform convolution. `PeakEstimate` remains null until a sample decoder exists.

Supported header combinations:
- PCM integer 16-bit
- PCM integer 24-bit
- IEEE float 32-bit
- Mono or stereo
- Sample rates from 8 kHz through 192 kHz

Not yet implemented:
- WAVE_FORMAT_EXTENSIBLE
- compressed WAV encodings
- actual sample decoding and sample-value validation
- file hashing and durable library indexing
- native DSP, audio device I/O and real-time processing
- WPF UI and GT-1 USB integration

## Validation status

- GitHub Actions run #244 completed successfully for commit `9d230b9f7fc1ae4dd5b95405dfa2d565b158ece7` (Restore, Build and Test).
- The subsequent hardening commits are newer than run #244 and still require their own CI result; do not treat the current branch HEAD as validated yet.
- No local Windows build was run in this environment.
- No live audio or GT-1 hardware test has been performed.

## Next implementation steps

1. Run CI against the hardened WAV inspector and expanded tests; fix any failures.
2. Add focused tests for odd-sized ancillary chunks and missing/duplicate chunks.
3. Implement bounded-memory PCM/float sample decoding and calculate peak, DC offset and non-finite sample checks.
4. Add SHA-256 fingerprinting and versioned sidecar metadata.
5. Prototype offline convolution with deterministic reference tests.
