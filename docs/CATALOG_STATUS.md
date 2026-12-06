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

## Cobertura efetivamente implementada no parser TSL

A seção abaixo descreve o que o parser apresenta hoje em tempo de execução. Ela não significa que todos os parâmetros internos de cada efeito estejam decodificados.

### Tipos com nomes implementados
- **PREAMP A** (`preamp_a_type`): IDs 0–26, incluindo ID 16 = BG Lead e ID 17 = BG Drive, após confirmação em presets e confronto com a lista do Parameter Guide.
- **FX1 e FX2** (`fx1_fx_type`, `fx2_fx_type`): IDs 0–22, lista compartilhada documentada. FX2 tem evidência direta em presets para os IDs 0, 3, 4, 5, 8, 10, 15, 16, 17, 18, 19, 21 e 22; os demais usam a lista comum documentada e validada em FX1.
- **OD/DS** (`od_ds_type`): IDs 0–21.
- **DELAY** (`delay_type`): IDs 0–6.
- **REVERB** (`reverb_type`): IDs 0–7.
- **PEDAL FX** (`pedal_fx_wah_type`): IDs 0–6.
- **CHORUS** (`chorus_mode`): 0 = Mono, 1 = Stereo 1, 2 = Stereo 2. São modos, não modelos de efeito. A enumeração segue a ordem apresentada no manual; a biblioteca examinada não forneceu amostras de Chorus ligado para confirmar independentemente cada valor.

### Estado de ativação
O parser lê separadamente cada campo `*_on_off`: 1 = Ligado, 0 = Desligado, outros inteiros = valor inválido, e valores ausentes ou não interpretáveis não são convertidos em zero. O identificador de tipo e o estado de ativação são campos distintos.

### Tipos ainda sem associação numérica validada
- **PREAMP B** (`preamp_b_type`): o campo é identificado como tipo, mas o ID 0 ainda não tem nome atribuído.
- **Compressor dedicado** (`comp_type`): o manual lista BOSS, HI-BAND, LIGHT, D-COMP, ORANGE, FAT, MILD e STEREO, mas não há amostra ativa suficiente para associar com segurança os IDs numéricos.
- **Send/Return**: `send_return_on_off` é lido; o modo/tipo ainda não tem associação numérica validada.
- **EQ, NS1 e NS2**: o estado de ativação é lido; os tipos e parâmetros internos ainda não são decodificados.

IDs desconhecidos permanecem explicitamente como mapeamento pendente. Não inferir um nome a partir de valores padrão, campos ausentes ou módulos desligados. O parser continua estrutural e somente leitura; os bytes originais são preservados e o documento não é declarado completo.

## Primeira transcrição de parâmetros por efeito

O arquivo `data/catalog/gt1-catalog.v0.1.json` recebeu a primeira ampliação de tabelas de parâmetros, baseada no Parameter Guide / Sound List, páginas impressas 6–7:

- **COMP**: TYPE (BOSS, HI-BAND, LIGHT, D-COMP, ORANGE, FAT, MILD, STEREO), SUSTAIN 0–100, ATTACK 0–100, LEVEL 0–100 e TONE −50 a +50.
- **LIMITER**: TYPE (BOSS, RACK 160D, VTG RACK U), THRESHOLD 0–100, RATIO 1:1–INF:1, LEVEL 0–100, ATTACK 0–100 e RELEASE 0–100.
- **T.WAH**: MODE (LPF/BPF), POLARITY (DOWN/UP), SENS, FREQ, PEAK e LEVEL (0–100).
- **GEQ**: bandas 100 Hz, 200 Hz, 400 Hz, 800 Hz, 1.6 kHz, 3.2 kHz e 6.4 kHz, mais LEVEL; faixa −20 a +20 dB.
- **PEQ**: LOW/HIGH GAIN e LEVEL (−20 a +20 dB), LM/HM FREQ (20 Hz–10 kHz), LM/HM Q (0.5–16) e LM/HM GAIN (−20 a +20 dB).
- **TONE MOD**: TYPE (FAT, PRESENCE, MILD, TIGHT, ENHANCE, RESO 1–3), LOW/HIGH (−50 a +50), LEVEL (0–100) e RESONANCE (0–100, somente para RESO 1–3).
- **GUITAR SIM**: oito opções de TYPE, LOW/HIGH (−50 a +50), LEVEL (0–100) e BODY (0–100, condicional aos tipos de simulação de corpo/acústica indicados no catálogo).

As listas TYPE acima são rótulos de interface documentados. A ordem apresentada no manual não foi convertida em IDs numéricos internos do TSL. A transcrição também não afirma que as chaves JSON correspondentes já foram identificadas. Os campos `sourcePage`, `unit`, `availability`, `enumSource` e `values` preservam proveniência e condições sem promover evidência incompleta a suporte de edição.

**Limitação desta etapa:** COMP e LIMITER descrevem famílias selecionáveis no slot FX1/FX2; não validam o mapeamento do compressor dedicado separado. A biblioteca de presets ainda não forneceu amostras ativas para validar o `comp_type` dedicado.

## Expansão da transcrição — páginas 8–11

A transcrição do catálogo foi ampliada para as tabelas de **A.GUITAR SIM, SLOW GEAR, OCTAVE, PITCH SHIFT, HARMONIST, OVERTONE, FEEDBACKER, AC.PROC., PHASER, FLANGER, TREMOLO, ROTARY, UNI-V, VIBRATO, CHORUS, SUB DELAY e PEDAL FX**. Foram registrados os nomes das opções, intervalos, unidades textuais, sincronização BPM e condições explícitas quando indicadas nas tabelas do Parameter Guide (páginas impressas 8–11).

O modelo `ParameterDefinition` e `EffectCatalogLoader` agora preservam também `Unit`, `SourcePage`, `EnumSource` e `SyncMode`, além de faixa, valores permitidos, estado de evidência e condição de disponibilidade. Isso evita perder a proveniência ou a semântica BPM quando o JSON é carregado para o domínio.

O catálogo possui agora 26 entradas de efeito/família, todas marcadas como `partially-transcribed`; nenhuma foi promovida a definição completa. Isso inclui famílias de FX1/FX2, efeitos dedicados, OD/DS, PREAMP e PEDAL FX. Os IDs numéricos internos do TSL e os identificadores de parâmetro ainda exigem auditoria independente antes de qualquer editor de valores.

## Expansão da transcrição — páginas 11–16

Foram acrescentadas ao JSON as definições de **PEDAL FX, NS, FOOT VOL, DELAY, REVERB, MASTER SETTING e MASTER EQ**, além da ampliação das listas de opções e parâmetros de **OD/DS e PREAMP**. A transcrição registra as faixas e condições documentadas, incluindo TAP TIME somente para PAN, parâmetros de modulação somente para MODULATE, parâmetros de Tera Echo, SPRING somente para Reverb Spring, e controles de wah/pitch bend do PEDAL FX.

O catálogo contém agora **32 entradas**, todas explicitamente `partially-transcribed`. A contagem não significa 32 efeitos totalmente decodificados: ainda não há correspondência validada entre cada nome de parâmetro do manual e as chaves internas do TSL, nem entre todas as opções de TYPE e seus códigos binários.

### PREAMP A — ID 16 confirmado como BG LEAD
A tabela PREAMP TYPE do Parameter Guide (páginas 12–13) apresenta BG LEAD imediatamente antes de BG DRIVE. A auditoria dos três LiveSets encontrou o ID 16 em seis patches, e o ID 17 em amostras separadas. O parser agora associa **16 = BG Lead** e mantém **17 = BG Drive**. Foram acrescentados testes específicos para os dois IDs. A confirmação combina a ordem oficial da lista com ocorrência real do ID 16 nos presets; a evidência de nome não depende apenas de inferência pela sequência.

### Limites mantidos
- Os parâmetros do catálogo são referência documental, não campos editáveis automaticamente.
- Opções de enumeração são nomes apresentados pela BOSS; não implicam códigos numéricos TSL.
- Faixas de valores do manual não demonstram, por si só, a codificação ou escala armazenada no arquivo.
- Os campos desconhecidos e bytes originais continuam preservados; não há gravação em preset ou comunicação com o hardware.

## Inventário de chaves TSL e primeiros vínculos semânticos

Foi criado `data/catalog/gt1-tsl-key-audit.v0.1.json` a partir de três arquivos Dropbox (`LiveSetNovo2024.tsl`, `GT-1_Rory Vox.tsl` e `Simple Drive.tsl`), totalizando 201 patches. Os três conjuntos apresentam o mesmo inventário de **1.040 chaves**; todas as chaves aparecem em todos os patches examinados. O arquivo registra tipos de valores, quantidade de valores distintos e mínimos/máximos observados, sem convertê-los em faixas de edição.

Os primeiros vínculos explícitos foram acrescentados em `tslKeys` nas definições de parâmetros e agora são preservados por `ParameterDefinition`/`EffectCatalogLoader`. Entre eles:
- COMPRESSOR dedicado: `comp_*`; COMP selecionável em FX1/FX2: `fx1_adv_comp_*` e `fx2_adv_comp_*`.
- CHORUS dedicado: `chorus_*`; CHORUS de FX1/FX2: `fx1_chorus_*` e `fx2_chorus_*`.
- PREAMP A/B: `preamp_a_*` e `preamp_b_*` para controles comuns.
- OD/DS, T.WAH, TONE MODIFY, GUITAR SIM, AC.PROC., SLOW GEAR, OVERTONE, FEEDBACKER, PHASER, FLANGER, TREMOLO, UNI-V, VIBRATO, SUB DELAY, PEDAL FX, FOOT VOL, DELAY, REVERB e NS têm vínculos iniciais para os campos com correspondência nominal direta.
- SEND/RETURN tem chaves identificadas, mas permanece `unverified`; sua escala e semântica não foram inferidas.

### Estados observados que não autorizam preencher enums
Nos 201 patches examinados, `comp_on_off`, `chorus_on_off` e `send_return_on_off` aparecem sempre como 0; `comp_type` também permanece em 0. Portanto, a amostra não valida os códigos numéricos dos tipos do compressor dedicado nem modos ativos de Chorus/Send Return. Os valores de `preamp_b_type` também não variam nessa amostra. O catálogo preserva essas limitações.

### Divergência de Graphic EQ
O Parameter Guide transcrito anteriormente descreve sete bandas, enquanto o inventário TSL apresenta dez chaves de banda (`31Hz` a `16kHz`) em FX1 e FX2. O mapeamento e a transcrição dessa família ficam bloqueados até reconciliar a tabela correta do manual e a estrutura efetiva do GT-1. Não converter valores observados (por exemplo, 20 ou 22) em dB sem confirmar a codificação.

A auditoria automática comparou cada `tslKeys` declarado no catálogo com o inventário observado: **344 vínculos declarados, 344 encontrados, nenhum vínculo apontando para chave ausente**. O teste `EveryDeclaredTslKeyExistsInTheObservedKeyInventory` agora impede que novos vínculos inexistentes sejam introduzidos sem atualizar primeiro a evidência. Isso confirma existência da chave, não sua escala, codificação ou semântica completa.

## Codificação composta de campos numéricos TSL

A análise dos três LiveSets encontrou **40 tripletos** no formato `campo`, `campo_h`, `campo_l`. Em todos os **201 patches** examinados, sem divergência, a relação observada é:

`campo = campo_h × 128 + campo_l`

Isso confirma a recomposição de um valor de 14 bits a partir de dois componentes de 7 bits para os campos identificados, incluindo `delay_delay_time`, `fx1_sub_delay_time`, `fx2_sub_delay_time` e `master_bpm`. A relação está registrada em `compositeFieldEncodings` no inventário e em `TslKeyEncoding` nos parâmetros já mapeados. Ela não determina unidade, escala musical, faixa válida ou conversão para milissegundos/BPM; esses significados continuam vinculados às tabelas e evidências específicas de cada parâmetro.

### REVERB no modo DELAY
A família REVERB agora também contém os cinco parâmetros específicos do modo `TYPE = DELAY`: DELAY TIME, DELAY FEEDBACK, DELAY HIGH CUT, DELAY E.LEVEL e DELAY D.LEVEL. As chaves `reverb_dd_*` foram identificadas no LiveSet de catálogo com os oito tipos de Reverb; os parâmetros ficam condicionados ao tipo DELAY conforme a tabela de controladores do Parameter Guide (p. 19 impresso). A faixa/unidade desses cinco campos não foi promovida a faixa editável nesta etapa.

### Pitch Shifter, Harmonist e controles MASTER
Os vínculos TSL foram ampliados para os dois sub-voices PS1/PS2 do Pitch Shifter, os sub-voices HR1/HR2 do Harmonist e os controles globais MASTER. PRE DELAY de Pitch Shifter e Harmonist reutiliza a relação de 14 bits validada no inventário. KEY do Harmonist e MASTER SETTING aponta para `master_key`; MASTER SETTING BPM usa `master_bpm` e seus componentes; MASTER EQ usa as cinco chaves `master_eq_*`. O vínculo demonstra correspondência de campo, não que cada sub-voice seja simultaneamente exibido ou editável em todos os modos.
