# Visual asset catalog audit

## Purpose

`VisualAssetCatalogAuditor` combines safe filename resolution with bounded-memory PNG structural inspection. It returns one result per manifest entry and aggregate counts. It is read-only: it does not rename, rewrite, delete, move, or export image files.

## Per-asset result

Each `VisualAssetAuditEntry` reports:

- Manifest asset ID and filename.
- File resolution status: `Available`, `Missing`, or `InvalidFileName`.
- PNG structural status when the file is available.
- Width, height, bit depth, color type, file length, and chunk count when parsed.
- A diagnostic message for missing files or invalid PNG structures.

An unavailable file has no PNG status because its contents were not inspected. Invalid filenames are isolated to their own entries; later assets are still audited.

## Aggregate summary

`VisualAssetAuditSummary` reports total assets, available files, missing files, invalid paths, structurally valid PNG files, and structurally invalid PNG files. The file availability counts and PNG validity counts are separate: a file can exist but contain an invalid PNG.

## Limitations

The PNG inspector validates the container structure and chunk CRCs, but does not decompress IDAT data or validate decoded pixels. Therefore, `ValidStructure` is not a guarantee that every image decoder will render the file. The audit also does not inspect visual appearance, transparency bounds, cropping, or whether a view is top/front/perspective; those remain separate review steps.

## Usage

Create a `VisualAssetPathResolver` with the explicitly selected asset directory, then pass it to `VisualAssetCatalogAuditor` and call `Audit(catalog)`. The auditor never uses manifest `sourcePath` values to locate files.
