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
- FX1 e FX2 compartilham várias famílias de efeitos, mas podem ter mapas de parâmetros próprios.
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
