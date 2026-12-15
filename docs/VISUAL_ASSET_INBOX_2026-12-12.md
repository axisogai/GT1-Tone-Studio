# Visual asset inbox inventory — 2026-12-12

## Source and scope

- Repository: `axisogai/GT1-Tone-Studio`
- Branch: `feature/pedal-color-coding`
- Intake directory: `dev-assets/inbox/`
- Inventory observed on 2026-12-12 after the user's upload.
- 56 PNG files, 34,423,022 bytes total (about 32.8 MiB), plus the inbox README.
- All files remain in the development intake directory. No image has been copied into application runtime assets.

## Generic pedal families

The filename suffix is treated as a provisional visual variant label. The number in the filename appears to describe the visible knob-count layout; it is not GT-1 parameter metadata.

| Enclosure color | Variants present | Additional `_nobg` copies |
| --- | --- | --- |
| Green | 5, 6 | — |
| Gray | 0, 2, 3, 4, 5, 6 | 2, 3 |
| Hot pink | 0, 2, 3, 4, 5, 6 | 0, 5 |
| Orange | 0, 2, 3, 4, 5, 6 | 0, 2 |
| Pink | 0, 3, 5 | — |
| Purple | 0, 2, 3, 4, 5, 6 | 3, 4 |
| Red | 0, 2, 3, 4, 5, 6 | 5, 6 |
| White | 0, 2, 3, 4, 5, 6 | 2, 3, 4 |
| Yellow | 0, 2, 3, 4, 5, 6 | — |

## Initial visual review

- Sampled files show a consistent generic BOSS-style stompbox enclosure with color variations and different control layouts.
- The `_nobg` suffix is preserved as a separate source variant; no assumption is made that it is pixel-identical to its same-number counterpart.
- These illustrations are generic artwork only. They do not establish a real BOSS model identity or a mapping to any GT-1 effect.
- The files are not yet technically audited. Dimensions, bit depth, PNG chunk/CRC integrity, alpha-channel behavior, visible bounds, SHA-256, duplicate detection, and source/provenance checks remain pending.

## Handling rules

1. Preserve every uploaded original and filename in `dev-assets/inbox/`.
2. Do not recolor, crop, compress, overwrite, or promote files during intake.
3. Do not create `visual-bindings` or effect mappings from color, filename, or knob count.
4. After technical audit, record verified metadata in a separate manifest. Only approved assets may be copied to runtime asset folders.
5. Keep knob count illustrative only; it must never be treated as the number or meaning of GT-1 parameters.
6. Keep the existing green-source alpha quarantine policy for the older colored asset separate; do not transfer that finding to these new green files without measurement.

## Current status

- Intake listing: verified.
- Sample visual review: completed for representative gray, green, orange, and purple files.
- Full technical audit: pending.
- Runtime packaging and WPF rendering: not started for this upload.
- Effect/model bindings: none created.

## New amplifier-stack intake — 2026-12-15

A separate image was added to the inbox after the 2026-12-12 generic-pedal batch:

| File | Size | PNG dimensions | PNG format | Visual identification | Status |
| --- | ---: | ---: | --- | --- | --- |
| `boss stack 4x2.png` | 1,800,283 bytes | 938 × 1336 | RGBA, 8-bit | Front-facing BOSS amplifier head above a large speaker cabinet | Runtime package; approved for two PREAMP models |

- Repository path: `dev-assets/inbox/boss stack 4x2.png`
- Git blob: `67359fa46c322fff75e21e02b92234bcf1a76274`
- The image was visually inspected. It depicts an amplifier stack, not a stompbox or pedalboard.
- The filename's “4x2” wording is retained as source naming only; the speaker configuration is not inferred from the grille.
- PNG structure was checked: signature and IHDR are valid; all IHDR/pHYs/cHRM/IDAT/IEND chunk CRCs pass. Dimensions are 938 × 1336, RGBA 8-bit, non-interlaced; SHA-256 is `8026de418841219924947c7479c02bfe3e99e5d4798cadb52f07a815110f23ef`.
- Pixel-level alpha histogram, visible-bound review and provenance review remain pending; the source remains unchanged.
- The owner approved this image as an illustrative reference only for PREAMP models `Stack Crunch` and `HiGain Stack`. A runtime copy is registered as `real-boss-stack-4x2-amplifier` at `data/assets/amplifiers/boss-stack-4x2.png`.
- No other amplifier model is mapped to this image. The image is not evidence of circuit/model emulation.
