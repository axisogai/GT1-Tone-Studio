# Intake audit — 2026-12-13

## Snapshot

- Repository: `axisogai/GT1-Tone-Studio`
- Branch: `feature/pedal-color-coding`
- Source directory: `dev-assets/inbox/`
- Branch head observed: `165ad1767cb500a411c5106614878f60f4905a81`
- Current directory inventory: 126 files total — 124 image files, one XLSX workbook, and `README.md`.
- This record covers the 14 PNGs and one workbook added by the three upload commits listed below. It does not replace the earlier 2026-12-12 generic-pedal inventory.

## Upload commits and additions

| Commit | Files added |
|---|---|
| `627e20f` | BOSS CS-3, BOSS DM-2, BOSS DC-2, BOSS DD-3, Roland RE-101 Space Echo |
| `3c2732a` | Arbiter Cry Baby, Jen Electronics Cry Baby Super, RMC Real McCoy 1, Shin-ei Uni-Vibe, Vox Modded V847, `cry_baby_v2.png`, `equivalencias_boss_gt1.xlsx` |
| `165ad17` | BOSS CH-1, BOSS PS-5, Vox V846 |

## Exact new files

| File | Bytes | Intake classification |
|---|---:|---|
| `BOSS CS-3 vetorial.png` | 1,042,104 | Named BOSS pedal illustration; review pending |
| `Boss - DM2 vectorial.png` | 506,684 | Named BOSS pedal illustration; review pending |
| `Boss dc2.png` | 381,237 | Named BOSS pedal illustration; review pending |
| `Boss dd3.png` | 600,302 | Named BOSS pedal illustration; review pending |
| `Roland - RE-101 Space Echo vectorial.png` | 890,713 | Named Roland equipment illustration; review pending |
| `Arbiter - Cry Baby vetorial.png` | 1,064,828 | Named wah illustration; review pending |
| `Jen Electronics - Cry Baby Super vectorial.png` | 558,946 | Named wah illustration; review pending |
| `RMC - Real McCoy 1 vetorial.png` | 140,420 | Named wah illustration; review pending |
| `Shin-ei - Uni-Vibe vectorial.png` | 764,634 | Named modulation equipment illustration; review pending |
| `Vox - Modded V847 vectorial.png` | 662,157 | Named wah illustration; review pending |
| `cry_baby_v2.png` | 640,180 | Unclassified image; visual review required |
| `Boss ch1.png` | 3,897,350 | Named BOSS pedal illustration; review pending |
| `Boss ps5.png` | 723,496 | Named BOSS pedal illustration; review pending |
| `Vox V846.png` | 662,157 | Named Vox wah illustration; review pending |
| `equivalencias_boss_gt1.xlsx` | 14,759 | User-provided equivalence reference; workbook content not yet parsed |

The 14 new PNGs total 12,535,208 bytes (11.95 MiB). Byte sizes are GitHub repository metadata, not a substitute for image decoding or integrity checks.

## Duplicate-object observations

The repository tree currently contains these exact Git-blob duplicates (same Git blob SHA-1, not merely similar filenames):

- `Vox - Modded V847 vectorial.png` and `Vox V846.png` — same 662,157-byte blob. Treat as one binary asset until visual/model review resolves the naming difference; do not bind the image to both model identities automatically.
- `Marshall 1959 · entrada I vetorial.png` and `Marshall 1959 · entradas I+II vetorial.png` — same blob.
- `VOX AC-30TB · drive vetorial.png` and `VOX AC-30TB · lead vetorial.png` — same blob.
- `boss eq7.png` and `boss ge7.png` — same blob.

Identical Git blobs establish byte identity only. They do not establish that both filenames or equipment labels are correct.

## Review status and safeguards

- GitHub directory listing and upload commit histories were inspected.
- The new image binaries have **not** passed visual review, PNG structural/CRC validation, dimension/alpha inspection, visible-bound analysis, SHA-256 hashing, licensing/provenance review, or WPF rendering checks.
- The workbook is present in the inbox, but its worksheet rows have not yet been extracted and cross-checked against the catalog.
- All new files remain unreviewed intake material. No new files were copied into `data/assets/`, no runtime manifest entries were added, and no effect/model/image bindings were created from filenames alone.
- Preserve originals. Any future corrected/derived image must be stored separately and documented.
- Continue to distinguish functional/user-reference equivalence from evidence of circuit-level emulation.
- No preset or hardware operation is involved.
