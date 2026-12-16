# Current verified snapshot — 2026-12-16

This section supersedes older status statements below when they conflict.

## Wah and Expression image intake
- The user uploaded a new batch in commit `1b64752962fb8e6214a167842b7fa09687c107ca` under `dev-assets/inbox/`: seven base/top pairs (Boomerang, BOSS Wah 2, Colorsound, Cry Baby, POD XT, RMC and Vox).
- PNG IHDR headers were read directly from the Git blobs. All 14 files are 832 × 1248 px, 8-bit RGBA (color type 6). All PNG chunk CRCs were verified, each file ends cleanly at IEND, and no trailing bytes were found. This confirms a shared canvas size and structural integrity, not the visible silhouette bounds or exact mechanical alignment.
- The existing split BOSS expression pair (`boss expressao base_transparent.png` and `boss expressao topo_transparent.png`) also uses 832 × 1248 RGBA. The older single image `boss expressao.png` is 848 × 1264 and must not replace the split pair.
- File sizes and Git blob IDs are recorded in `docs/WAH_EXPRESSION_ASSET_INTAKE_2026-12-16.md`; the machine-readable pair list is `dev-assets/inbox/layered-pedal-intake.v1.json`. All pairs remain unapproved and disabled for runtime. The seven new pairs and the existing BOSS Expression pair were previewed individually; no gross alignment defect was visible at preview scale. Boomerang and POD XT are provisionally categorized as expression/treadle illustrations, without asserting a specific GT-1 effect. Exact alpha bounds, hinge/contact geometry and WPF composition remain pending.
- The original uploads remain unchanged in `dev-assets/inbox/`. No inbox image is used by the application at runtime. Pixel-level alpha histogram, visible-pixel bounds, hinge/contact alignment, visual approval, SHA-256 and provenance/licensing review remain pending.

## Layered pedal presentation groundwork
- Added `LayeredPedalAssetDefinition` in Core to model a base image behind a top image, using one shared canvas/aspect ratio and one top-layer transform (offset, scale, rotation and pivot).
- Added a cross-platform validator for relative asset paths, finite canvas/transform values and normalized pivot coordinates. Windows drive-rooted and UNC paths are rejected even when validation runs on a non-Windows host.
- Added `PedalTreadleMotion`: PEDAL POS 0–100 maps linearly to -15° / 0° / +15° at positions 0 / 50 / 100; out-of-range values are clamped and non-finite values rejected.
- Added xUnit coverage for shared-canvas pairs, path traversal/rooted paths, invalid aspect ratio/scale/pivot, non-finite transforms and treadle travel.
- Added a dedicated WPF `Pedais Wah / Expression` preview tab. Eight base/top pairs (seven new pairs plus the existing BOSS Expression pair) are packaged under `data/assets/pedals/layered-preview/` as preview-only copies that reuse the exact inbox Git blobs; originals remain unchanged.
- The preview renders base first and top second in identical 280 × 420 bounds. The base remains fixed; only the top rotates with the PEDAL POS slider. The initial pivot (50% width / 10% height) is explicitly provisional and requires per-model calibration. The old Studio View animation that rotated the whole single-image pedal has been removed to avoid implying incorrect mechanics.
- The preview tab is isolated from preset semantics and hardware. Production Studio View bindings remain pending until the user validates the layered appearance and per-model hinge/switch alignment. The manual acceptance procedure is in `docs/WINDOWS_PEDAL_LAYER_PREVIEW_TEST_2026-12-16.md`.

## Repository and safety
- Working branch: `feature/pedal-color-coding`; PR #1 remains open and Draft, targeting `main`. No merge or change to `main` has been performed.
- Latest code commits for this work: `89cc617` (layered model), `d447fb6` (tests), and `46f41aa` (cross-platform path validation). The asset intake report is in `3064dda`.
- CI for the latest WPF preview code commit `1067053ca0a36c463884c34b0def5c5a44765212` completed successfully in Windows Preview Package run `49713366029`: Restore, Build, Test, self-contained Windows x64 Publish, ZIP creation and artifact upload all passed. Artifact `GT1-Tone-Studio-Windows-x64-preview` (ID `16961370253`) is available from the run page. The downloaded inner ZIP was verified: 96,107,956 bytes, 453 entries, `ZipFile.testzip()` clean, 16 layered PNGs present; SHA-256 `83a55a4f7ce45e2751fd4e32c6d60cda0dd8d5d8803e4d62a4f8d9d04c2917e4`. PR #1 is still open and Draft; no merge.
- No preset bytes, hardware, or device memory are modified. No hardware connection, preset load, or write operation is part of this work.

---

# Current verified snapshot — 2026-12-15

This section supersedes older status statements below when they conflict.

## Latest repository state
- Working branch: `feature/pedal-color-coding`; PR #1 remains open and Draft, targeting `main`. No merge or change to `main` has been performed.
- The BOSS stack illustration `boss stack 4x2.png` is packaged at `data/assets/amplifiers/boss-stack-4x2.png` and registered as `real-boss-stack-4x2-amplifier`.
- Owner-approved illustrative mapping is restricted to PREAMP models `Stack Crunch` and `HiGain Stack`. Other amplifier models retain no image unless separately approved.
- Studio View uses the same stack image in the selected-module preview and the module cards. The image is presentation-only; it does not assert a hardware/model emulation or change preset data.
- PNG signature, IHDR, all chunk CRCs and SHA-256 were verified. Dimensions: 938 × 1336; RGBA, 8-bit; file size: 1,800,283 bytes; SHA-256: `8026de418841219924947c7479c02bfe3e99e5d4798cadb52f07a815110f23ef`. Pixel-level alpha histogram, visible-bound review and provenance review remain pending.
- CI for the Windows preview package passed on commit `bed410c23f40c238f3c6424e4140e0376da7eb8d` (Restore, Build, Test, self-contained Publish, ZIP and artifact upload). The user confirmed the Windows application opened successfully on 2026-12-15; this validates first launch only, not every screen or TSL import. See `docs/WINDOWS_PREVIEW_ACCEPTANCE_2026-12-15.md`. No preset bytes, hardware, or device memory are modified; no hardware connection or write operation is part of this work.

---

# Current verified snapshot — 2026-12-12

This section supersedes older status statements below when they conflict. The historical implementation notes are retained as a development record.

## Application and parser
- Desktop application: WPF on `.NET 10.0-windows`.
- Local preset library supports indexing, hashing, search, duplicate detection and read-only inspection.
- The current TSL import path uses `Gt1TslParser`; it recognizes LiveSet/patch summaries and active-effect summaries. Semantic parameter decoding, a verified complete effect-block model, and safe preset editing/serialization are not yet implemented.
- The Studio View is a read-only projection of the currently exposed effect summaries. It does not yet share a semantic selection/document model with a Signal Chain or parameter editor.
- No hardware communication, preset writing, or preset loading is implemented in this workflow.

## Visual assets and presentation
- Generic pedal color rules and the 13-image generic pedal inventory are documented. Their PNG source bytes are still not packaged in the repository; the local UI falls back safely when they are absent.
- The green generic pedal source remains quarantined for alpha/transparency review. Phaser uses a neutral generic illustration with a green category indicator.
- Outfit variable font is bundled as a WPF Resource with its SIL OFL 1.1 license. The current Studio View effect-name label uses Outfit SemiBold. Editable faceplate overlays, verified model-code data, and measured letter spacing remain future work.
- Real-equipment WebP records are metadata-only. WPF WebP decoding, binary packaging, image approval, and effect bindings remain pending.
- Dropbox previously exposed three EQ PNGs, six generic pedal PNGs, and three BOSS amplifier images under `/GT1`; their binary audit and application packaging remain separate pending work.\n- On 2026-12-12, the user uploaded 56 additional generic BOSS-style pedal PNGs (34,423,022 bytes) into `dev-assets/inbox/` on `feature/pedal-color-coding`. The set contains nine enclosure-color families and multiple visible-knob layouts, including separately named `_nobg` variants. Listing and representative visual samples were checked; full PNG/alpha/dimension/SHA-256/duplicate audit is pending. The intake inventory is recorded in `docs/VISUAL_ASSET_INBOX_2026-12-12.md`. No new manifest entries, runtime assets, or effect/model bindings have been created.

## Validation and delivery
- GitHub Actions run `48294952974` for commit `fb6ee185027f93cbafc66302073ba27257d6d81b` completed successfully on 2026-12-09. Setup .NET 10, Restore, Build, and Test all passed.
- PR #1 remains open and Draft, targeting `main`. No merge has been performed.
- The latest validation is CI evidence; the application has not yet been manually launched and visually checked on the user's Windows machine.

---

# Implementation status

## Implemented in the initial code foundation

- Core immutable-ish domain records and source-byte retention.
- Effects catalog loader for schema 0.1.0 JSON.
- Catalog structural validation: required fields, duplicate IDs, block references and numeric ranges.
- Evidence status is retained; incomplete effect families produce explicit warnings.
- Preset parser and serializer interfaces establish a local-only boundary.
- A primeira projeção pura da Studio View foi adicionada em `GT1.Editor.Core/Presentation/StudioViewProjection.cs`: preserva a ordem dos blocos, identificadores brutos, estado ON/OFF/não informado e seleção, sem modificar o documento. Testes automatizados cobrem ordem, identificadores, estado desconhecido, seleção e retenção dos bytes.
- Foi adicionado `UnrecognizedPresetParser`, um parser fail-closed provisório: enquanto o layout GT-1 não estiver comprovado por fixtures, mantém o arquivo inteiro como registro opaco, não cria blocos/efeitos e marca o documento como incompleto. Testes cobrem preservação byte a byte, entrada vazia e isolamento do buffer do chamador. Isto não é um parser GT-1 funcional nem autoriza edição/serialização do preset.
- Read-only raw binary inspector reports file size, SHA-256, bounded hex dump, distinct byte values and longest adjacent repeated-byte run. It makes no assumptions about GT-1 offsets or record semantics.
- Local file inspection service reads preset files asynchronously with cancellation support and leaves source files unchanged.
- `PresetFileImportService` now reads a selected local file asynchronously and passes its bytes to an injected `IPresetParser`; it has no save, serializer or device-transport path. Automated tests verify source-file preservation, argument validation and cancellation. The currently available `UnrecognizedPresetParser` deliberately returns an incomplete opaque document, so importing a file does not yet decode GT-1 preset names, blocks or parameters.
- A WPF "Importar preset" tab now opens a local `.TSL` file through a file picker and displays path, byte length, SHA-256, parser version, opaque raw-record metadata and diagnostics. It uses `UnrecognizedPresetParser`, labels the document incomplete and makes no edits to the source file. This is an initial import/inspection UI, not a functioning GT-1 preset decoder or editor; CI validation is pending.
- Raw binary comparer reports SHA-256 values, common prefix length, differing-byte count and contiguous difference ranges, including file-length differences.
- Comparison reports can be formatted as structured JSON or human-readable text with offsets, hexadecimal bytes and an explicit warning that raw offsets are not decoded GT-1 fields.
- Local export service writes JSON or text reports as UTF-8 without BOM; preset input files remain read-only.
- Local file comparison service compares two files asynchronously without modifying either source.
- Directory inventory scans local files (optionally recursive and filtered by search pattern), streams SHA-256 calculation, totals file count/size and groups exact duplicates by length plus hash.
- Inventory results can be exported as JSON or readable text; reports include file paths, sizes, hashes and duplicate groups, and explicitly state that preset contents have not been decoded.
- xUnit coverage added for inspector hash/dump output, repeated-byte runs, truncation, empty input and invalid options.
- File-service tests cover local file inspection, source-byte preservation, blank paths and cancellation.
- Binary comparison tests cover identical inputs, grouped adjacent changes, differing file lengths and empty inputs.
- Report tests cover JSON fields/ranges, text offsets/disclaimer and local UTF-8 exports.
- Directory inventory tests cover totals, deterministic file ordering, exact duplicate detection, search patterns, recursion, missing directories and cancellation.
- Inventory report tests cover JSON data, readable duplicate summaries and UTF-8 export without BOM.
- Persistent local preset library index stores versioned file metadata and SHA-256 hashes in a separate JSON file; unchanged files reuse cached hashes when path, length and last-write timestamp match, while added/changed files are rehashed and removed files disappear from the refreshed index.
- Library index refresh rebuilds duplicate-aware inventory, supports cancellation, and writes the index through a temporary file followed by replacement only after a complete scan. The preset source files are never modified.
- xUnit tests added for first-run hashing, cache reuse, changed/new/removed files and cancellation preserving the previous index.
- Local library query service supports case-insensitive name/path/hash search, extension and file-size filters, duplicate-only/non-duplicate filtering, selected-path filtering, deterministic sorting and paging without reopening or modifying preset files.
- Query result reports the total match count before paging. Validation rejects negative paging/size values and inverted size ranges.
- UI-neutral library presentation service maps queried index entries into display rows with relative folder, extension, byte-size label, UTC modification time, SHA-256, duplicate flag/count and selected state. It can also group the current page by folder; the service remains independent of WPF and never opens preset files.
- In-memory library selection state supports select, deselect, toggle, select-many/select-visible, clear and independent snapshots keyed by full path. Selection is only UI state and does not trigger file operations.
- Initial Windows WPF application project added as `GT1.Editor.App`, targeting `.NET 8.0-windows` and registered in the solution. The initial window exposes the local preset library with folder indexing, name/path/hash search, duplicate filtering, flat and folder-grouped views, multi-selection and status feedback.
- WPF ViewModels and commands connect the presentation/query/index services without moving library logic into the UI project. The index cache is stored under the user's LocalApplicationData folder; selected preset source files are only read during indexing.
- The WPF shell is an initial library workflow, not yet the full preset editor. Signal Chain, Studio View, effect editing, preset save-as/export workflow and device communication remain pending.
- xUnit tests added for folder grouping, relative paths, duplicate indicators, display-size labels, query/selection projection and selection-state behavior. These tests are committed but have not yet been executed.
- xUnit tests added for search, combined filters, duplicate detection, selection, sorting, paging and invalid query arguments.
- xUnit test project added with coverage for catalog loading, partial-evidence warnings, duplicate IDs, unknown block references, inverted parameter ranges and malformed JSON.

- Initial visual asset inventory added at `data/assets/asset-manifest.v1.json`: 38 user-supplied PNG assets from Dropbox `/GT1` (18 amplifiers, 18 pedals/processors, 2 expression pedals).
- Visual asset preservation/audit workflow documented in `docs/VISUAL_ASSET_PIPELINE.md`; pixel-level metadata and GT-1 effect mapping are intentionally still pending.
- Read-only Windows PowerShell 5.1 asset audit script added at `tools/AssetAudit/Inspect-VisualAssets.ps1`, with usage and output documentation in `docs/VISUAL_ASSET_AUDIT.md`. It reports dimensions, SHA-256, alpha/transparency, visible-pixel bounds and margins; it has not yet been run against the user's local Dropbox folder.
- Initial Studio View visual contract documented in `docs/STUDIO_VIEW_VISUAL_CONTRACT.md`, including shared state with Signal Chain, asset/effect identity separation, approval rules and acceptance criteria. WPF implementation remains pending.
- Separate visual binding registry added at `data/assets/visual-bindings.v1.json`; it intentionally contains no approved mappings yet and defines generic fallbacks.

- A dedicated `GT1.Editor.Infrastructure` project now loads the visual asset manifest and binding registry independently of the GT-1 domain model.
- Visual asset loading validates schema-version agreement, required metadata, unique asset IDs/filenames, supported categories, fallback definitions and the safety policy.
- Binding validation rejects unknown asset IDs, invalid relationship/approval/view values, exact matches without approval and approved mappings without evidence. Unapproved mappings are surfaced as non-selectable warnings.
- A read-only visual asset path resolver now resolves PNG filenames only beneath an explicitly configured local asset directory; manifest source paths are never used as filesystem paths.
- The resolver rejects traversal/directory components and non-PNG names, and reports missing files so the UI can use a generic fallback without failing preset editing.
- Asset view metadata now validates the current `unverified` value used by the manifest.
- xUnit tests added for safe resolution, missing assets, traversal rejection and ignoring manifest source paths. Tests remain unexecuted locally.
- A dedicated "Assets visuais" tab is now connected to the WPF shell through a separate visual-audit view model; it lets the user enter the local PNG folder, run the audit asynchronously and review per-file status, PNG structure, dimensions, format, size and diagnostics alongside aggregate counts.
- The app project copies the versioned asset manifest and visual binding registry into its output directory so the UI loads the same validated catalog as the infrastructure layer. The Dropbox asset directory remains user-configurable and is never assumed.
- The visual audit tab is read-only and does not alter source images, preset data or effect mappings. UI integration is committed but has not yet been compiled or manually exercised on Windows.
- A read-only visual asset catalog auditor now combines safe path resolution and PNG structural inspection, returning one diagnostic entry per manifest asset without stopping when a file is missing or its filename is unsafe.
- Aggregate visual audit counts distinguish total assets, available files, missing files, invalid paths, structurally valid PNGs and structurally invalid PNGs. Per-file metadata includes dimensions, bit depth, color type, byte length and chunk count where available.
- xUnit tests added for mixed valid/missing/invalid assets, independent per-entry results, aggregate counts and empty catalogs. Tests remain unexecuted locally; the auditor has not yet been run against the user's Dropbox asset directory.
- Auditor behavior and limitations are documented in `docs/VISUAL_ASSET_CATALOG_AUDIT.md`.
- A read-only, bounded-memory PNG structural inspector validates signature, chunk boundaries, CRC-32, IHDR format/dimensions, IDAT/IEND structure and trailing bytes.
- PNG inspection reports dimensions, bit depth, color type, interlace method, file length and chunk count; it does not decompress pixel data and therefore is not a complete image decoder.
- xUnit tests cover valid structure, invalid signature, CRC corruption, truncation, invalid dimensions and trailing data. Tests remain unexecuted locally.
- xUnit tests added for all 38 current manifest entries, category totals, empty/unreviewed mappings, duplicate IDs, unsafe policy and approval/evidence requirements. These tests are committed but have not yet been executed in a local .NET environment.


- The WPF `Importar preset` tab now presents a bounded raw hex dump (up to 256 bytes), distinct-byte count and longest adjacent repeated-byte run, using `PresetBinaryInspector`. These are descriptive byte statistics only; they do not infer GT-1 fields or structures.
- GitHub Actions run #52 passed Restore, Build and Test after correcting the nested folder-group `DataTemplate` markup.
- Raw inspection metrics are now exposed in the import view; CI validation for this latest UI change is pending.

## Deliberately not implemented yet

- A GT-1 binary parser or writer. The exact record layout and checksum/length behavior must be established from user-supplied preset files and verified fixtures before writing.
- Device transport, MIDI SysEx, USB/Bluetooth control, and all write operations.
- Full effect/parameter/enum catalog transcription.
- Full WPF preset editor, Signal Chain and Studio View (only the initial local-library shell exists).

## Safety invariants

- Imported source bytes are retained separately from interpreted values.
- Unknown records must remain available for lossless round-trip.
- No original preset is overwritten by import or analysis.
- No device write command is sent by this stage.

- A read-only **Catálogo técnico** tab is now connected to the WPF shell. It loads `data/catalog/gt1-catalog.v0.1.json` through `EffectCatalogLoader`, lists effect families, filters by name/module/evidence status and displays parameter ranges, units, documented enum labels, conditional availability, source pages, TSL key bindings and composite-key encoding metadata.
- The catalog view reports the current evidence status and loader warnings. It does not expose parameter editing, write preset files or communicate with the GT-1. Unverified fields and incomplete effect definitions remain visibly marked.
- The WPF app copies the runtime effect catalog JSON to its output directory and references `GT1.Editor.Effects` directly. The UI integration is committed; GitHub Actions run #162 passed Restore, Build and Test. A manual Windows visual check is the remaining acceptance step.


## Pedal color identity — specification added

- Added `data/assets/pedal-color-rules.v1.json` as the single versioned source for generic pedal color categories, hex values, precedence, fallback and presentation-only safety rules.
- Extended `docs/STUDIO_VIEW_VISUAL_CONTRACT.md` with the approved mapping: Phaser green, Flanger purple, Overdrive yellow, Distortion orange, Delay pink, Booster white, other Modulations blue, and all remaining/unknown categories black.
- The same classification result is intended for both Signal Chain and Studio View; a shared presentation service must own the resolution.
- This is a specification/data milestone only. Runtime loading, schema validation, category resolution, shared view projection, legend UI and WPF rendering are not implemented by these documentation/data changes.
- The supplied generic pedal ZIPs were audited separately; their images must remain immutable. Any recolored derivative requires a separate generated file and audit record. The green pedal's irregular alpha remains a separate asset-quality issue.


## Pedal color resolver — Core implementation started

- Added `PedalColorResolver` in `GT1.Editor.Core/Presentation`. It accepts an explicit effect-category key and returns a presentation-only color descriptor (category key, label, color name, hexadecimal value and fallback flag).
- The resolver implements the approved precedence: Phaser green and Flanger purple are resolved before broad Modulation blue; Overdrive yellow, Distortion orange, Delay pink and Booster white have dedicated colors; missing/unknown categories use black.
- Added xUnit tests for every approved color, case-insensitive lookup, Portuguese category labels, Phaser/Flanger precedence and black fallback.
- This change does not yet connect effect-category metadata to the current effect catalog or preset blocks. It intentionally does not infer categories from effect names, block IDs or pedal artwork.
- The resolver and tests are committed on `feature/pedal-color-coding`; CI/build results are pending. The WPF Signal Chain, Studio View and legend are not yet wired to this resolver.
- The JSON rule catalog remains the versioned design contract. A runtime JSON loader/schema consistency check is still required before treating the JSON file as the runtime source of truth.


## Effect category metadata — catalog integration

- Extended `EffectDefinition` with optional `CategoryKey`; existing catalog entries remain compatible and unclassified entries remain null.
- `EffectCatalogLoader` now reads the explicit `category` field from the GT-1 catalog. It does not infer categories from effect names.
- Added explicit metadata for PHASER, FLANGER, modulation-family effects, DELAY/SUB DELAY and the OD/DS family.
- OD/DS classification is intentionally deferred to its selected TYPE value: documented boost types resolve white, overdrive types yellow and distortion/fuzz types orange. Unrecognized values remain black.
- Added loader tests for category metadata and resolver tests for representative OD/DS type values.
- This is catalog/model integration only. The preset block-to-catalog lookup and shared WPF Signal Chain/Studio View projection still need implementation. The current preset parser's enum-value decoding must be verified before passing an OD/DS TYPE into the resolver; raw numeric values must never be guessed.


- Added `PedalColorBlockResolver` to match a parsed preset block to explicit catalog metadata. It matches a known effect ID first, then permits a unique OD/DS block-family match; ambiguous FX1/FX2 families and unknown IDs use black.
- Added a verified alias for the parser's existing `TUBE_SCREAM` identifier to the documented `T-SCREAM` OD/DS algorithm label. No raw numeric enum is interpreted as a display label.
- Added tests for Phaser resolution, OD/DS Tube Screamer resolution and ambiguous/unknown fallback.
- CI initially exposed a mismatch for the literal `T-SCREAM` enum label; the resolver normalization was corrected and the subsequent CI run passed. The newest catalog-block resolver tests are awaiting the current CI run.

- The block resolver uses catalog IDs first and permits only the unique OD/DS family fallback. A regression test covers the existing `TUBE_SCREAM` parser identifier; it is normalized to the documented T-SCREAM algorithm before color classification.
- The first compile of the direct `EffectDefinition` overload tests found missing model namespace imports; the test file now imports `GT1.Editor.Core.Models`. The latest commit is awaiting CI validation.


## Studio View — primeira prévia WPF

- Adicionado `StudioViewViewModel`, que transforma os resumos de efeitos reconhecidos pelo parser TSL em itens visuais de apresentação, sem alterar os bytes ou o documento de origem.
- A nova aba `Studio View` permite selecionar um patch do LiveSet, visualizar os módulos encontrados e consultar nome, estado e classificação visual do item selecionado.
- A classificação utiliza as categorias explícitas do catálogo; OD/DS usa o rótulo de algoritmo já apresentado pelo parser. Categorias ausentes ou desconhecidas permanecem pretas. Amplificadores são identificados separadamente.
- A legenda aprovada está visível na aba. A cor é apenas apresentação e não altera o preset.
- Limite importante: o parser TSL atual ainda não produz blocos semânticos completos nem parâmetros editáveis. Esta tela é uma prévia baseada em resumos de módulos, não a Studio View final baseada em `PresetDocument`.
- Ainda pendentes: importar os PNGs genéricos auditados para o pacote do aplicativo, renderizar os pedais reais, separar a área de amplificadores, criar Signal Chain e sincronizar seleção/painel de parâmetros entre as duas vistas.
- O CI da nova integração WPF está em execução; não considerar esta etapa validada até Restore, Build e Test concluírem com sucesso.


## Generic pedal illustration inventory

- The source archives were located in the ChatGPT Library under `/GT1 Pedalboard`, not in Dropbox: `boss color.zip` and `boss generico`.
- Audited 13 PNGs: seven colored three-knob generic pedals and six neutral generic pedals with two-, three-, and four-knob variants.
- The seven colored files have 896×1200 dimensions. The six neutral files have 1920×2568 dimensions.
- SHA-256 values, dimensions, visible knob counts, intended visual category, and provenance are recorded in `data/assets/generic-pedal-assets.v1.json`.
- The green colored PNG has approximately 46.18% partially transparent pixels and is quarantined from production use pending a separately documented alpha correction. Its original remains unchanged.
- The white three-knob neutral generic pedal is provisionally suitable for the Booster visual category. The other neutral variants are layout-only alternatives; knob count is not parameter count.
- These are generic BOSS-style illustrations, not evidence that a given GT-1 effect corresponds to a real BOSS pedal model.
- The archives and PNG bytes are not yet packaged in the WPF application. The manifest is in the repository; asset packaging/rendering remains a separate pending step.


### Asset installation and WPF rendering

- Added `tools/AssetAudit/Install-GenericPedalAssets.ps1`. It extracts only the 13 inventoried PNGs from the two source archives, verifies every SHA-256 against the manifest, preserves source archive files, skips already-correct destinations, and refuses to overwrite a destination with different bytes.
- The WPF project now copies `data/assets/pedals/**/*.png` to the output directory when those files have been installed.
- Studio View now resolves the generic illustration by approved color category: blue, yellow, orange, pink, purple and black use the corresponding colored source image; Booster uses the neutral white three-knob variant.
- The green source remains excluded pending alpha review; Phaser temporarily uses a neutral three-knob generic illustration with a green category strip. This does not infer a hardware model.
- If the local images have not been installed, the view retains the category strip and card without failing.
- The application package still does not contain the PNG bytes from the Library archives. Local installation of the two source archives is required before the pedal illustrations appear.

## Auditoria complementar de equipamentos reais — 2026-12-08

- Inspecionados visualmente e por metadados 30 WebP individuais da Biblioteca do ChatGPT em `/GT1 Pedalboard`: 29 conteúdos únicos, todos decodificáveis e com transparência preservada.
- Identificada uma duplicata binária: os dois arquivos nomeados como variantes Marshall 1959 possuem o mesmo SHA-256 e bytes idênticos. Os originais foram mantidos.
- Dimensões, bytes, percentuais de transparência/alpha parcial e SHA-256 dos 30 arquivos foram registrados em `docs/REAL_EQUIPMENT_ASSET_AUDIT.md`.
- Localizados assets complementares na pasta `/AmpAll`: referências de wah Cry Baby e Colorsound e uma imagem BOSS treadle em vista superior que pode servir como candidato genérico de pedal de expressão. Ainda não há auditoria dos bytes/hashes desses arquivos.
- Folhas de contato, recortes de faceplate e capturas de tela do aplicativo foram classificados como referências, não como equipamentos individuais.
- Nenhum desses novos arquivos foi empacotado na aplicação e nenhuma associação com efeitos GT-1 foi aprovada. O catálogo atual aceita apenas categorias já definidas e o resolvedor de caminho limita-se a PNG; suporte a WebP e novas categorias de equipamento é uma etapa de implementação separada.
- O relatório de auditoria foi adicionado à branch `feature/pedal-color-coding`. CI do commit de documentação `a7e7770` (run #211) concluiu Restore, Build e Test com sucesso.

## Catálogo de equipamentos reais e suporte inicial a WebP — 2026-12-08

- Criado `data/assets/real-equipment-manifest.v1.json`: inventário separado com 29 imagens WebP únicas auditadas, hashes SHA-256, dimensões, tamanho em bytes, categoria, origem e estado `unreviewed`.
- A duplicata Marshall 1959 foi excluída do conjunto de assets únicos, mas permanece documentada na auditoria; nenhum original da Biblioteca foi apagado ou alterado.
- O loader do catálogo agora aceita categorias `wah`, `rack-processor` e `cabinet`, além das categorias existentes, e valida nomes PNG/WebP.
- O resolvedor seguro de caminhos agora reconhece extensões PNG e WebP e informa o formato detectado. Continua limitado ao nome do arquivo, impedindo traversal e ignorando caminhos de origem externos.
- Testes adicionados para resolução WebP, extensão não suportada e carregamento das novas categorias.
- Limitação deliberada: reconhecer/resolver WebP não equivale a decodificá-lo na interface WPF. O renderizador atual e o auditor estrutural ainda são orientados a PNG; decodificação WebP, auditoria estrutural WebP e empacotamento dos binários continuam pendentes. Até lá, nenhum WebP real é selecionado nem exibido na Studio View.
- Todos os assets reais permanecem sem associação GT-1 (`gt1EffectMapping: null`) e sem aprovação (`approvalStatus: unreviewed`). Os pedais genéricos coloridos continuam sendo a apresentação visual padrão.


## Imagens ilustrativas BOSS no catálogo BOSS ↔ GT-1 — 2026-12-13

- Revisadas visualmente dez imagens PNG do inbox do Git. Os rótulos visíveis identificam BF-3, CS-3, DS-1, NS-2, PH-3, RV-6, SL-20, TE-2, TR-2 e VB-2.
- Corrigido o nome incorreto do arquivo de Slicer: o desenho mostrava SL-20, não SL-2. O original no inbox foi preservado; a cópia organizada passou a se chamar `boss-sl20.png`.
- Confirmado no cabeçalho PNG: 8-bit RGBA (color type 6) e canal alfa presente. Isso não mede a extensão de pixels transparentes nem a qualidade das bordas.
- Criadas cópias explícitas em `data/assets/pedals/boss/`. O glob já existente no WPF (`data/assets/pedals/**/*.png`) as inclui no output sem empacotar a pasta de candidatos inteira.
- Manifesto atualizado com dez IDs `*-illustration`, dimensões, bytes, Git blob SHA-1, caminhos de origem/runtime e aprovação limitada a uso ilustrativo. SHA-256 do arquivo ainda não foi calculado; os SHA-1 registrados são identificadores Git, não substitutos de SHA-256.
- O catálogo de equivalências agora associa os dez modelos/famílias aos efeitos de consulta fornecidos. A associação continua sendo referência funcional/de usuário; não prova emulação circuital nem correspondência de parâmetros.
- A aba BOSS ↔ GT-1 agora carrega a imagem selecionada com `BitmapImage`, valida o nome de arquivo, usa carregamento `OnLoad` e mantém mensagem de fallback quando a imagem está ausente ou não pode ser decodificada.
- Os dez PNGs foram aprovados apenas como ilustrações de catálogo. Os WebP preexistentes permanecem `unreviewed`; nenhum asset genérico foi removido e a Studio View continua usando seus próprios visuais genéricos.
- CI para os commits de assets/documentação está sendo executado; o CI da alteração de código e XAML ainda precisa concluir. Nenhum teste manual do aplicativo foi realizado nesta sessão.


## Studio View — selected equipment thumbnail and Tape Delay controls (2026-12-14)

- The selected-block details panel now shows the selected module's generic equipment thumbnail alongside its name and visual classification. Amplifier blocks intentionally omit pedal artwork.
- The DELAY block's TAPE algorithm now exposes a dedicated illustrative control row: TIME, FEEDBACK, HIGH CUT, and E.LEVEL. The knobs are separate visual elements, shown only for Tape Delay.
- These controls are explicitly presentation-only: they do not read, alter, or write preset parameter values. The TSL semantic parameter decoding/editing work remains separate and pending.
- Implementation commits: 2e706735 (selected thumbnail), 28dbcaa2 (Tape Delay control classification and visuals), and 7c6ea5b4 (visibility trigger correction).
- CI has not yet reported a run for the latest branch head; Restore, Build, Test, and in-app visual review remain unverified for these changes.

## Tycobrahe Octavia — integração visual no Studio View — 2026-12-15

- A imagem original `dev-assets/inbox/Tycobrahe - Octavia vectorial.png` foi preservada e uma cópia de runtime foi instalada em `data/assets/pedals/fuzz/tycobrahe-octavia.png`.
- O Studio View seleciona essa imagem especificamente para `OD/DS → OCT FUZZ`; a regra não altera parâmetros, som, algoritmo nem dados do preset.
- O manifesto registra dimensões verificadas de 896 × 1200 px, PNG RGBA de 8 bits e presença de canal alfa. A auditoria limita-se ao cabeçalho PNG; percentual de transparência/alpha parcial e SHA-256 permanecem pendentes.
- O ID `real-tycobrahe-octavia` consta no conjunto de assets empacotados. CI do commit `4ac7b5e` concluiu Setup .NET 10, Restore, Build e Test com sucesso.
- A associação é visual/ilustrativa e aprovada pelo usuário. Nenhum equipamento foi conectado e nenhum preset foi lido ou escrito nesta etapa.
