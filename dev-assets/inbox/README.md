# Development attachments inbox

This directory is the shared intake area for development-only reference material.

## What belongs here

- Application screenshots, UI captures, error dialogs and build/test logs.
- Reference images for pedals, equalizers, amplifiers, heads, cabinets and other equipment.
- ZIP archives containing related image sets.
- Technical PDFs, notes and other supporting documents.

## Handling rules

1. Files in this directory are **unreviewed input**, not production assets.
2. Do not reference files here from the application at runtime.
3. Before promoting an image into `data/assets/` or application resources, inspect its contents and record its dimensions, format, transparency/alpha behavior and SHA-256 hash.
4. Check licensing and provenance before redistributing third-party material.
5. Do not create effect-to-equipment bindings based only on visual similarity or filenames; require technical evidence.
6. Keep original uploads unchanged. Put corrected/derived versions in a separate reviewed location and document how they were derived.
7. Use descriptive filenames. For screenshots, include a short topic and date where practical, e.g. `studio-view-layout-2026-12-11.png`.

## Upload guidance

Upload files or ZIP archives directly into this directory using GitHub's web interface. Keep individual files reasonably sized; GitHub blocks ordinary Git files larger than 100 MiB, and browser uploads may have lower limits. For very large collections, split archives into smaller parts or use Git LFS only after the repository's LFS support and quota are confirmed.

Never upload passwords, access tokens, private keys, personal identification documents or unrelated confidential data.
