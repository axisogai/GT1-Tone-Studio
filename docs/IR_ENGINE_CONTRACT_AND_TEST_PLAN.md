# IR engine contract and test plan

Status: design contract only. This file does not claim that a native engine exists.

## Responsibilities

### .NET side

- Own IR library metadata and sidecar profiles.
- Validate paths and user intent before asking the native engine to load a file.
- Enumerate devices and request session configuration through an audio-backend abstraction.
- Display engine state and diagnostics.
- Never call blocking file decode or DSP work from the WPF UI thread.

### Native side

- Own decoded IR buffers and convolution state.
- Accept a prepared IR representation or a validated file-loading request through a non-real-time control path.
- Process audio blocks without allocation, file access, UI callbacks or unbounded locks.
- Expose explicit lifecycle and error codes.
- Never read or write GT-1 preset files or communicate with GT-1 preset-memory protocols.

## Initial conceptual API

The names below are illustrative contract names, not implemented symbols.

- `engine_create(config) -> engine_handle`
- `engine_get_capabilities(handle) -> capabilities`
- `engine_load_ir_async(handle, request_id, source) -> accepted/error`
- `engine_set_parameter(handle, parameter, value) -> accepted/error`
- `engine_process(handle, input, output, frame_count) -> status`
- `engine_get_status(handle) -> status_snapshot`
- `engine_stop(handle)`
- `engine_destroy(handle)`

The eventual ABI must define calling convention, integer widths, buffer ownership, channel layout, sample format, error lifetime, thread-safety and version negotiation. Do not pass managed object references or WPF types across the boundary.

## IR validation result

Validation should return structured diagnostics, not a single boolean:

- file readable / malformed container
- supported codec / unsupported codec
- sample rate and channel count
- frame count and duration
- finite sample check
- peak and DC offset
- estimated decoded memory
- warnings for clipping, silence, unusually long files or suspicious metadata

## Deterministic offline tests

1. Delta/identity IR: output equals input within numerical tolerance.
2. Known impulse: output samples match expected convolution and alignment.
3. Silence in: silence out; silence IR: defined zero-output behavior.
4. Mono IR with mono and stereo input: documented channel policy.
5. Stereo IR with stereo input: independent channel behavior and no unintended crossfeed.
6. Resampling: known test tones and impulse alignment across 44.1/48 kHz.
7. Gain: measured dB change matches requested value within tolerance.
8. Bypass: output matches dry path within the declared tolerance and alignment.
9. Invalid WAV: no crash, no partial state replacement.
10. IR replacement: repeated swaps do not leak or free buffers while processing.
11. Lifecycle: repeated create/start/stop/destroy is safe.
12. Oversized IR: deterministic rejection or explicit resource warning.

## Windows live-audio tests

- Input/output device enumeration and unavailable-device behavior.
- Duplex stream start/stop and channel selection.
- Device removal while streaming and recovery after reconnection.
- Buffer sizes and sample rates supported by each device.
- Callback underrun/dropout counters.
- Measured round-trip latency using loopback or an external measurement method.
- Verify GT-1 USB capture and playback separately before advertising connected mode.

## User acceptance gate

The user is asked to connect the GT-1 only after an executable Windows prototype can:
1. select the GT-1 input/output where exposed by the installed driver;
2. pass dry audio with stable monitoring;
3. load a known test IR and enable/disable convolution;
4. report sample rate, buffer size, errors and measured latency;
5. stop safely without changing any GT-1 preset or memory.

No manual test is needed for the design and offline DSP milestones.
