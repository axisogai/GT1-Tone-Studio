# Visual asset path resolution

## Implemented

- Added a read-only path resolver that receives an explicitly configured local asset directory.
- Resolves assets using the manifest `fileName` only; `sourcePath` is descriptive metadata and is never trusted as a local path.
- Rejects directory components, traversal attempts, non-PNG filenames and paths that do not remain beneath the configured directory.
- Reports `Available`, `Missing` or `InvalidFileName` so the presentation layer can use a generic fallback when an image is absent.
- Does not decode, rewrite, copy, optimize or otherwise modify PNG files.
- The catalog loader now explicitly accepts and validates `unverified` as an asset view value, matching the current manifest.

## Tests added

- Existing PNG resolves beneath the configured root.
- Missing PNG returns a fallback-ready result.
- Parent traversal, Windows-style traversal, nested paths, empty names and non-PNG files are rejected.
- Manifest `sourcePath` cannot redirect resolution outside the configured root.

## Not yet verified

The tests have been committed but not executed in a local .NET environment. The resolver does not yet decode images or verify PNG integrity/dimensions; those remain part of the separate local asset audit.
