# BOSS real-equipment image candidates

These files are staged as candidate visual assets copied by Git tree reference from `dev-assets/inbox/`. The original inbox files remain unchanged.

## Status

- Candidate-only; not approved for application runtime.
- Not included by the WPF project content rules.
- No semantic GT-1 parameter or knob mapping is implied.
- The image/model match, transparency, crop, orientation and visual legibility still require review.
- Keep the generic pedal illustration as fallback until an individual candidate is approved.

## Candidate inventory

| Candidate file | BOSS model | Intended GT-1 lookup association | Review note |
|---|---|---|---|
| `boss-bf3.png` | BF-3 | FLANGER | Candidate image |
| `boss-cs3.png` | CS-3 | COMPRESSOR | Candidate image; existing WebP also remains unreviewed |
| `boss-ds1.png` | DS-1 | DISTORTION | Candidate image |
| `boss-ns2.png` | NS-2 | NS | Candidate image |
| `boss-ph3.png` | PH-3 | PHASER | Candidate image |
| `boss-rv6.png` | RV-6 | REVERB | Candidate image |
| `boss-sl2.png` | SL-2 | SLICER | Exact model is SL-2, not SL-20 |
| `boss-te2.png` | TE-2 | TERA ECHO | Candidate image |
| `boss-tr2.png` | TR-2 | TREMOLO | Candidate image |
| `boss-vb2.png` | VB-2 | VIBRATO | Candidate image |

## Promotion gate

Before runtime use, inspect each source image and record its dimensions, SHA-256, alpha-channel properties, visual-review result and approval status in the asset manifest. Then add only approved files to the runtime asset folder and update the WPF packaging rule. Do not modify the originals or promote the entire candidate directory.
