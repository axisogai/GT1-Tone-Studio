# PNG structural inspection

## Purpose

Provide a read-only, bounded-memory inspection of visual PNG assets before they are consumed by the Studio View.

## Checks performed

- PNG signature.
- Chunk type syntax and chunk boundaries.
- CRC-32 for each chunk.
- Exactly one 13-byte IHDR as the first chunk.
- Non-zero dimensions and legal bit-depth/color-type combinations.
- PNG compression, filter and interlace method fields.
- IDAT presence and an empty IEND after image data.
- No bytes after IEND.
- Unknown critical chunks are rejected.

The inspector streams chunk payloads through a fixed-size buffer and does not allocate memory proportional to image size.

## Output

The result includes structural status, dimensions, bit depth, color type, interlace method, file length, chunk count and an error when invalid.

## Limitations

This is structural validation, not full image decoding. IDAT compressed pixel data is not decompressed, so the inspector does not prove that every pixel scanline is decodable. Full decode, alpha bounds, visible margins, pixel format and SHA-256 remain part of the separate asset audit workflow.

## Safety

The inspector opens files read-only and never rewrites, optimizes, copies or changes original PNGs.
