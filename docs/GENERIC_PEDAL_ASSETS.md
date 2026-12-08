# Generic pedal illustration assets

## Source archives

The two source archives are stored in the ChatGPT Library under `/GT1 Pedalboard`:

- `boss color.zip`
- `boss generico` (ZIP archive without a file extension)

They are generic BOSS-style illustrations only. They do not identify the real hardware used by any GT-1 algorithm.

## Installation

Download both archives from the ChatGPT Library to a local folder. From the repository root, run:

```powershell
.\tools\AssetAudit\Install-GenericPedalAssets.ps1 `
  -ColoredArchive "C:\Users\<usuario>\Downloads\boss color.zip" `
  -NeutralArchive "C:\Users\<usuario>\Downloads\boss generico"
```

The script:
- extracts only the 13 expected PNG files;
- checks each SHA-256 against `data/assets/generic-pedal-assets.v1.json`;
- copies them under `data/assets/pedals/colored` and `data/assets/pedals/neutral`;
- leaves both source archives unchanged;
- skips files already installed with the expected hash;
- refuses to overwrite an existing file with a different hash.

After installation, build the WPF solution again. The app project copies installed PNGs into its output directory. If the images are absent, Studio View remains usable with color strips only.

## Category to illustration

| GT-1 presentation category | Visual asset |
| --- | --- |
| Modulation | Blue generic pedal |
| Overdrive | Yellow generic pedal |
| Distortion | Orange generic pedal |
| Phaser | Neutral gray three-knob generic pedal plus green category strip |
| Delay | Pink generic pedal |
| Flanger | Purple generic pedal |
| Booster | Neutral white three-knob generic pedal |
| Other / unclassified | Black generic pedal |

The green colored source is intentionally excluded from the application mapping until its alpha defect is reviewed. Its source image is retained in the archive and fully inventoried. No automatic recoloring or destructive correction is performed.

The neutral two-/four-knob variants remain available for future layout decisions. Knob count is illustrative only; it is not the number of GT-1 parameters and does not change preset semantics.
