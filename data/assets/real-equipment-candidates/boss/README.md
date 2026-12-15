# BOSS real-equipment image candidates

These candidate images were copied by Git tree reference from `dev-assets/inbox/`. Original inbox files remain unchanged.

## Review status

- All ten files received a visual identity review and PNG-header metadata audit.
- The visible model labels match the inventory below, with one correction: the former `boss-sl2.png` was renamed `boss-sl20.png` because its artwork is an SL-20.
- Each file is PNG RGBA, 8-bit, with an alpha channel. This confirms channel presence, not that every outer pixel is fully transparent.
- The artwork is a rendered illustration, not evidence of an official BOSS-supplied source image or exact physical-product geometry.
- Candidate-only: not approved for application runtime.
- The WPF project does not package this candidate directory.
- No GT-1 parameter, knob count, parameter order or circuit-emulation mapping is inferred.
- Generic pedal illustrations remain the fallback whenever a specific image is absent or cannot be loaded.

## Candidate inventory

| Candidate file | BOSS model | GT-1 lookup association | Dimensions | Review |
|---|---|---|---:|---|
| `boss-bf3.png` | BF-3 | FLANGER | 864 × 1152 | Visible label matches |
| `boss-cs3.png` | CS-3 | BOSS COMP | 864 × 1152 | Visible label matches |
| `boss-ds1.png` | DS-1 | DISTORTION | 864 × 1152 | Visible label matches |
| `boss-ns2.png` | NS-2 | NS | 864 × 1152 | Visible label matches |
| `boss-ph3.png` | PH-3 | PHASER | 864 × 1152 | Visible label matches |
| `boss-rv6.png` | RV-6 | REVERB | 864 × 1152 | Visible label matches |
| `boss-sl20.png` | SL-20 | SLICER | 1152 × 864 | Corrected from mistaken SL-2 filename |
| `boss-te2.png` | TE-2 | TERA ECHO | 864 × 1152 | Visible label matches |
| `boss-tr2.png` | TR-2 | TREMOLO | 864 × 1152 | Visible label matches |
| `boss-vb2.png` | VB-2 | VIBRATO | 864 × 1152 | Visible label matches |

## Remaining asset-quality checks

The catalog uses these images as illustrative references only. Before considering them authoritative equipment photography or replacing the generic visual language elsewhere, verify alpha pixel bounds, edge quality and exact physical-product geometry. Git blob SHA-1 values identify source objects; they are not SHA-256 file digests. The candidate inbox remains the preserved source, and the app packages only the ten explicit copies under `data/assets/pedals/boss/`.
