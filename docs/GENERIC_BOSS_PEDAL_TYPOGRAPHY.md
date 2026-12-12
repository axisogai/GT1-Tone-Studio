# Generic BOSS-style pedal typography

## Purpose and boundary

The generic pedal illustrations may use a BOSS-inspired typographic treatment for their editable pedal-name and model-name labels. The result must remain an original generic illustration: do not reproduce the BOSS wordmark, official logos, exact copyrighted label artwork, or imply that a generic pedal is a real BOSS product.

This rule applies to labels rendered by GT1 Tone Studio over generic pedal artwork. It does not alter the source PNGs and does not rename or reclassify real equipment assets.

## Font decision

1. **Primary: Outfit**, weights 500 or 600. Use restrained positive letter spacing. This is the default for generic pedal names and model-like labels.
2. **Fallback for small UI text: Plus Jakarta Sans**, weights 500/600, when Outfit becomes hard to read at the actual rendered size.
3. **Questrial** is an optional light/open treatment only where the label needs a thinner appearance. It has a single regular style, so do not simulate unsupported heavy weights.
4. Community-made "Boss Pedal OTF Font", "Japan Stompbox" or similar replicas are excluded by default. Consider them only after verifying the exact font file's provenance, redistribution terms, and license compatibility for a distributed app.

Outfit's upstream repository declares SIL Open Font License 1.1. Plus Jakarta Sans is also distributed under SIL OFL 1.1. Questrial is available through Google Fonts under an open font license. Before shipping any font binaries, pin the exact upstream version, include its OFL.txt and copyright notice, and re-check the license in the downloaded package. The font file must not be sold by itself.

## Label treatment

- Pedal name: Outfit 600, uppercase, modest tracking (starting point: 0.04em to 0.07em).
- Model code (for example, OD-2): Outfit 600 or 500, uppercase, tighter tracking (starting point: 0.01em to 0.03em).
- Secondary descriptors: Outfit 500; use Plus Jakarta Sans 500 if legibility at small sizes is better.
- Keep text contrast high and avoid excessive tracking that makes short codes or narrow pedal faces wrap.
- Keep labels within the existing artwork's safe area. Use text measurement and clipping/wrapping rules rather than shrinking the whole pedal or changing the layout.
- Test at the actual Studio View card size and at Windows display scaling values used by the app.

## Special lettering and model codes

A standard font is an approximation, not a promise of exact BOSS-era lettering. For distinctive short codes, numerals, or wordmarks (for example, OD-2), use a dedicated original vector glyph/word-shape authored for this project, or adjust tracking and per-character spacing locally. Do not distort the entire font, use horizontal scaling as a shortcut, or substitute an official logo. Vector lettering must remain separate from the generic source image and have its own provenance.

## WPF implementation guidance

The current application is WPF on .NET 10 for Windows. Do not add Web CSS or Android resource instructions to this desktop project.

When the label-overlay component is implemented:

- Bundle the upstream Outfit variable TTF as a WPF Resource at `src/GT1.Editor.App/Assets/Fonts/Outfit-Variable.ttf`, with the matching upstream `OFL.txt` copied beside the app output.
- Reference the embedded family through the WPF FontFamily resource `pack://application:,,,/Assets/Fonts/#Outfit`; runtime use is offline and does not call Google Fonts.
- Reusable WPF styles are defined for pedal names and model codes. The first integration applies Outfit SemiBold to the existing Studio View effect-name label only; it does not move or resize cards, images, grids, margins, or templates.
- WPF `TextBlock` does not expose a CSS-like `letter-spacing`/`CharacterSpacing` property. The initial implementation deliberately avoids unsupported XAML properties; measured glyph tracking and dedicated vector lettering remain follow-up work.
- Keep names data-bound and separate from the original PNG. The model-code style is available but is not yet applied because the current parser does not provide a distinct verified model-code field.
- Add/retain tests for resource packaging and long-name clipping before expanding label placement. The existing UI remains read-only.

Current WPF style integration (effect-name text only; the layout and pedal image remain unchanged):

~~~xml
<Style x:Key="GenericPedalNameStyle" TargetType="{x:Type TextBlock}">
    <Setter Property="FontFamily" Value="{StaticResource PedalLabelFont}" />
    <Setter Property="FontWeight" Value="SemiBold" />
    <Setter Property="TextWrapping" Value="Wrap" />
</Style>
~~~

Do not use a `CharacterSpacing` XAML attribute on WPF `TextBlock`: it is not a WPF property. If tracking is later required, implement and test a measured text-rendering component rather than inserting spaces into effect names.

## Current implementation status

This is an approved visual-design rule, not a claim that the application already renders editable pedal labels. The current Studio View selects generic pedal images and displays module/effect text in separate UI elements; it does not yet compose editable text onto the pedal face. Do not alter the existing layout until the label-overlay feature is implemented and tested.
