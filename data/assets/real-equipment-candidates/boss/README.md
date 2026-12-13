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
- Keep the generic pedal illustration as fallback until a candidate is explicitly promoted.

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

## Promotion gate

Before runtime use, inspect actual alpha values and visual bounds, calculate SHA-256 from the complete file bytes, and record a per-asset approval decision. Then copy only approved files to the runtime asset folder and update the WPF packaging rule. Do not package this candidate directory wholesale.
