# Catálogo técnico — status v0.1

## Fontes primárias
- `GT-1_parameter_e01.pdf` — Parameter Guide / Sound List, Roland/BOSS, 2016.
- `GT-1_eng02_W.pdf` — Owner's Manual, Roland/BOSS, 2016.
- `BTS_GT-1_e01_W.pdf` — BOSS TONE STUDIO for GT-1 manual.

## Princípios
1. O nome de exibição deve respeitar a nomenclatura do manual sempre que possível.
2. Identificadores internos/abreviações devem ser registrados separadamente do nome de exibição.
3. Faixas e enumerações só podem ser preenchidas quando confirmadas no manual ou por evidência binária validada.
4. Parâmetros ausentes não significam valor zero ou parâmetro inexistente.
5. O catálogo deve distinguir suporte documentado, suporte observado em preset e hipótese ainda não validada.

## Cobertura estrutural identificada
- Blocos principais: FX1, OD/DS, PREAMP, FX2, DELAY, REVERB, PEDAL FX, FOOT VOL, NS, MASTER e controles.
- FX1 e FX2 compartilham a mesma lista de tipos segundo o Parameter Guide da BOSS; os mapas de parâmetros continuam separados por slot.
- Chorus dedicado: `chorus_mode` é o parâmetro MODE documentado no Parameter Guide (p. 10): 0 = MONO, 1 = STEREO1, 2 = STEREO2. O parser apresenta esses nomes separadamente da flag `chorus_on_off`; valores fora de 0–2 permanecem pendentes. A biblioteca de presets examinada contém exemplos com modo 1, mas a correspondência completa dos três valores vem da enumeração documentada no manual.
- Mapeamento numérico FX1/FX2: IDs 0–22 seguem a ordem do catálogo FX1 já auditado. Para FX2, há confirmação direta em presets ativos para os IDs 0, 3, 4, 5, 8, 10, 15, 16, 17, 18, 19, 21 e 22; os demais reutilizam a lista comum documentada e a ordem validada em FX1, sem alegar observação direta em preset FX2.
- Evidências FX2: LiveSetNovo2024 (99 patches), Room (4 patches), JCM Simulator, Killing in the Name, Mesa Boogie e outros presets da biblioteca Dropbox. O parâmetro `fx2_on_off` é lido separadamente de `fx2_fx_type`; o ID só é apresentado como efeito ativo quando a flag está ligada.
- Testes automatizados cobrem os 23 IDs FX2 e mantêm o marcador de mapeamento pendente para ID 23 ou superior.

- PREAMP inclui TYPE, GAIN, LEVEL, BASS, MIDDLE, TREBLE, PRESENCE, BRIGHT e SP TYPE, com disponibilidade condicional conforme o tipo de preamp.
- OD/DS inclui ON/OFF, TYPE, DRIVE, TONE, E.LEVEL, BOTTOM e D.LEVEL.
- O manual lista famílias como COMP, LIMITER, T.WAH, GEQ, PEQ, TONE MOD, GUITAR SIM, A.GUITAR SIM, SLOW GEAR, OCTAVE, PITCH SHIFT, HARMONIST, OVERTONE, FEEDBACKER, PHASER, FLANGER, TREMOLO, ROTARY, UNI-V, VIBRATO, CHORUS e SUB DELAY.
- DELAY e REVERB têm parâmetros específicos por tipo; não tratar todos os tipos como um único conjunto universal.
- PEDAL FX oferece tipos de wah e pedal bend, com parâmetros específicos por família.

## Pendências de catalogação
- Transcrever integralmente tabelas de tipos e parâmetros por família.
- Capturar limites, unidades, defaults e enums com página de origem.
- Validar aliases e nomes internos usados nos dados de patch.
- Modelar dependências condicionais por tipo de efeito.
- Validar mapeamento entre parâmetro oficial e identificador binário.

## Critério de conclusão
Um parâmetro só será marcado como `verified` quando houver nome, tipo, faixa/enumeração e referência de página (quando aplicável), sem divergência entre fonte e transcrição. O catálogo v0.1 é uma base estrutural, não uma declaração de cobertura completa.
