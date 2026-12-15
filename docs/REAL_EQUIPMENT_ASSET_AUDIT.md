# Auditoria de assets de equipamentos reais

Data da auditoria: 2026-12-08  
Origem principal: Biblioteca do ChatGPT, pasta `/GT1 Pedalboard`  
Escopo: inspeção visual e metadados dos 30 arquivos WebP individuais disponíveis. Os arquivos originais não foram modificados.

## Resultado

- 30 arquivos WebP inspecionados.
- 29 imagens distintas por SHA-256.
- 1 duplicata binária: `Marshall 1959 · entrada I vetorial.webp` e `Marshall 1959 · entradas I+II vetorial.webp`. Os dois arquivos têm exatamente os mesmos 46.628 bytes e o mesmo SHA-256; os nomes não representam duas artes diferentes.
- Todos os 30 arquivos abrem como WebP RGBA.
- A transparência foi preservada. Alguns arquivos têm pixels parcialmente transparentes em pequenas proporções; isso não foi tratado como defeito automaticamente.
- Nenhuma imagem foi recolorida, recortada, redimensionada ou substituída.

## Inventário WebP

A coluna “alpha parcial” informa a porcentagem de pixels cujo alpha está entre 1 e 254. “Transparente” inclui pixels com alpha 0.

| Arquivo | Dimensões | Bytes | Transparente | Alpha parcial | SHA-256 |
|---|---:|---:|---:|---:|---|
| BOSS BD-2 vetorial.webp | 1103×1963 | 73832 | 12,300% | 0,000% | caac0ae94ed00e9f373f26f56276ce32f992aec4f9fcac07533d64c9eb5093bf |
| BOSS CS-3 vetorial.webp | 849×1500 | 67262 | 12,596% | 0,000% | adc11b66bddbbf8f8aab27e4ea09c3770d51477bcc8d971a395aaafd2bf277e4 |
| BOSS MT-2 vetorial.webp | 1092×2070 | 186124 | 5,134% | 0,000% | a96895872033ca41d6a33d10a97b9cceee2c781407996fc30ee1fc1f7f5b2a58 |
| BOSS OD-1 vetorial.webp | 1019×1826 | 61660 | 11,090% | 0,000% | 06024eedfe1f0df9fc94cf27f6a97b206935f4931ca1e5f65040adbdcd39e7bd |
| BOSS OD-2 vetorial.webp | 848×1264 | 36642 | 47,723% | 0,304% | 046123877abf2b9c0772fda4e28b4fc004fdaa646a58f65b1e33e48cab3d73cf |
| Bogner Uberschall · alto ganho vetorial.webp | 1905×810 | 42414 | 13,984% | 0,000% | 075e00508b1e125bc21e231f22d1cab7eea66d19ee20b601149db9fef3110b54 |
| Dan Armstrong Orange Squeezer vetorial.webp | 994×986 | 61252 | 4,351% | 0,000% | 4a133525c29b02117db65aa8b47d0e08f67a5d3d274b6a6593a6accac1836b69 |
| EHX Big Muff vetorial.webp | 1327×1629 | 181540 | 3,894% | 0,000% | d8b6bd5bd141eedd12a44e793ac95fe57ce20e6fb7398571603df8e98c66209b |
| Fender Bassman 4x10 vetorial.webp | 1371×1466 | 163872 | 10,193% | 0,000% | bf9aedb18034326410e7ed3ea1cd70770abb7aa9cb1ae3859d94ac787b460618 |
| Fender Deluxe Reverb vetorial.webp | 1200×896 | 143896 | 0,993% | 0,152% | 2f8957651445011cb58f9b4f43a2e85bf65d3d58df52f0f765179776eaec6956 |
| Fender Pro Reverb vetorial.webp | 1200×896 | 178044 | 15,632% | 0,405% | b2dd2c85a0459c95450189fa321ea2b544742c4ebed8eade2974b793a7d77c3d |
| Fender Twin Reverb.webp | 1200×896 | 200232 | 3,462% | 0,147% | 92357751056d8f338b507b286645f884914b9abb0c2ebb12082d334979f310f6 |
| Fuzz Face vetorial a.webp | 1200×896 | 65878 | 44,006% | 0,330% | 327e2b0f18356d1adb59cdfc4042caef8d4d49c152e817a135d39070dfb4c967 |
| Hughes & Kettner Triamp AMP3 vetorial.webp | 1376×768 | 67484 | 38,119% | 0,391% | 3607811fa76a8bf40be57bfaa6fe590b7f3a1646f8801b2d66074b2c2d24c9ea |
| Ibanez TS-808 vetorial.webp | 1147×1836 | 79450 | 13,488% | 0,000% | 674d70ad6a02eb19d614c2c3ab66e07570fdbb26cc1b48df769c6f9ee789e167 |
| MESA Boogie combo · lead vetorial.webp | 1273×1157 | 51368 | 5,830% | 0,000% | b2c21afe23c1bce9c64502fe8189bf42677a37b80dfcf0b971a72e641270b732 |
| MESA Dual Rectifier · Modern vetorial.webp | 1568×1262 | 248874 | 5,609% | 0,000% | 4a4e64117f3623532b310b7ae8541d5ea8e1c948e3f84ef5584054e5a4b3fd02 |
| MESA Dual Rectifier · Vintage vetorial.webp | 1430×1447 | 379240 | 5,738% | 0,000% | b9ca014a8cffd08594a12661a6c62e2746294e50f107f80752df1d583e56c75f |
| MXR Dyna Comp vetorial.webp | 914×1668 | 57392 | 8,750% | 0,000% | 917387afeaa8d8a25545d242ca74d728de415230c7d3c967833613fdfb33c189 |
| Marshall 1959 · entrada I vetorial.webp | 1376×768 | 46628 | 38,554% | 0,338% | db9dc01af351cff1a24ffdd7d3aab8adb6615350c1c27728c7435a4f50d7fece |
| Marshall 1959 · entradas I+II vetorial.webp | 1376×768 | 46628 | 38,554% | 0,338% | db9dc01af351cff1a24ffdd7d3aab8adb6615350c1c27728c7435a4f50d7fece |
| Marshall GUVNOR vetorial.webp | 1052×1820 | 87152 | 7,861% | 0,000% | 49843db3f0ce327fe493e6d36af304b007334fdaa99bfe2c956e6c3ea3c0698b |
| Matchless D-C-30 VETORIAL.webp | 1462×1116 | 171670 | 6,676% | 0,000% | d2b70ff9e086065e2145305f8b2068e25d4e551408643988b5a2bbec16c9c75e |
| Octave fuzz vetorial.webp | 848×1264 | 32872 | 42,667% | 0,319% | 083ef770ad1ad938c6bc4b2dcc3004d2f1d1df1f7d191b063dbe0bbe39442daa |
| Orange Rockerverb · canal sujo vetorial.webp | 1230×737 | 65250 | 12,997% | 0,000% | 71bc41485819dcd158ced16558bdc65566faa729183cd0078fabe0921ad4f585 |
| Peavey EVH 5150 · lead vetorial.webp | 1558×768 | 82662 | 13,432% | 0,000% | 3f5124740d3be90b1b2db0e4877d9294fc15eb7636ea1ef4eafd1fbe8acfffff |
| Roland JC-120 vetorial.webp | 1433×1123 | 89060 | 3,890% | 0,000% | bd3bc770600ace95749b27adebca24ea99db4d86823a0b77ed558f00edfc14b7 |
| Soldano SLO-100 vetorial.webp | 1528×635 | 216998 | 11,835% | 0,000% | 07cea04109bc3a537dd051e8285d6a45f834e61e51ee7654674f02ea489382e8 |
| dbx 160X vetorial.webp | 2016×336 | 33446 | 8,217% | 0,000% | 62b91d667b8424d9fb9c6ee8cb88664b38357a50806ec3b86d020904c2b47e9b |
| pedal_cinza_compressor_boss_original.webp | 1072×2151 | 45136 | 3,543% | 0,000% | 5cb196134442a513bb7bf7dfbbeb7c649fc466a72cecd14b125b68c19421db44 |

## Outros assets localizados na Biblioteca

A busca pela Biblioteca revelou materiais complementares fora de `/GT1 Pedalboard`:

- `/AmpAll/Jen Electronics - Cry Baby Super.webp`: imagem de um wah Cry Baby em perspectiva.
- `/AmpAll/Colorsound - Wah part of vintage Wah-Fuzz.webp`: imagem do wah Colorsound Wah-Fuzz-Straight.
- `/AmpAll/Pedais Wah Cry Baby e Colorsound*.png`: cinco versões de uma composição com os dois wahs. São imagens de referência/composição, não cinco equipamentos diferentes.
- `/1000985997.png`: ilustração de um pedal de expressão/treadle BOSS em vista superior. A imagem não permite confirmar o modelo exato; classificar como candidato genérico, não como equipamento identificado.
- `/GT1 Pedalboard/generic_sheet.png` e `color_sheet.png`: folhas de contato dos pedais genéricos já inventariados nos ZIPs; não são assets individuais de execução.
- `chart-1.png` e `chart-1(1).png`: recortes muito semelhantes de uma face de pedal verde; manter como referências, não cadastrar como dois equipamentos.
- `chart-2.png`: recorte de face de pedal BOSS amarelo OD-2; referência visual, não imagem integral de equipamento.
- Os arquivos `1000989404*.webp`, `1000989405.webp` e `1000987373.webp` são capturas de tela do aplicativo móvel mostrando seleção/visualização de efeitos, não imagens isoladas de equipamentos.

Os arquivos complementares foram inspecionados visualmente por prévia da Biblioteca, mas seus bytes originais, dimensões e hashes ainda não foram auditados. Portanto, não foram incluídos no inventário técnico dos 30 WebP acima.

## Política de integração

1. Manter categorias separadas: pedal de efeito, amplificador/cabeçote/combo, equipamento rack, wah e pedal de expressão.
2. Não tratar o nome do arquivo como prova de que o equipamento corresponde ao algoritmo selecionado no GT-1.
3. Não usar uma imagem de equipamento real como fallback para um efeito sem associação documental.
4. Não confundir os pedais BOSS genéricos coloridos com equipamentos reais; o sistema de cores permanece apresentação semântica do efeito GT-1.
5. O pedal cinza identificado como compressor BOSS permanece sem modelo confirmado.
6. Não importar as folhas de contato, capturas de tela ou recortes de painel como se fossem equipamentos completos.
7. Não remover a duplicata Marshall da Biblioteca nem alterar os originais. No catálogo do aplicativo, evitar duplicar a mesma imagem sob duas variantes sem evidência visual distinta.
8. Nenhum PNG/WebP desta auditoria foi adicionado ao pacote da aplicação. A integração dos arquivos binários deve ocorrer em etapa própria, com verificação de licença/origem, hash, resolução, transparência e política de fallback.

## Próxima etapa técnica

Criar um manifesto versionado para os assets reais e integrar primeiro a separação de categorias e os estados de aprovação ao catálogo visual. A seleção de uma imagem real deve depender de uma associação explícita aprovada; até lá, a Studio View deve continuar usando as ilustrações genéricas e os cartões de amplificador separados.
