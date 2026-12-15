# Auditoria visual das variantes genéricas de pedais — 2026-12-14

## Escopo e regras

- Repositório: `axisogai/GT1-Tone-Studio`.
- Branch: `feature/pedal-color-coding`.
- HEAD de código inspecionado: `fe19ee4b2f1fe29d58ca18cc611d230a625608f1`.
- Fonte: arquivos PNG já presentes em `dev-assets/inbox/`.
- Inspeção estática e visual de amostras, sem editar ou recomprimir os originais.
- Estas artes são pedais genéricos ilustrativos; não representam modelos BOSS reais, não identificam algoritmos GT-1 e não estabelecem equivalência sonora.
- A quantidade de knobs desenhados é somente uma variante visual. Não representa a quantidade de parâmetros do efeito, nem deve limitar controles reais da interface.

## Variantes neutras observadas

A família `boss grey` apresenta variações visuais com 0, 2, 3, 4, 5 e 6 knobs:

| Arquivo | Knobs visíveis | Observação |
|---|---:|---|
| `boss grey 0.png` | 0 | Corpo com footswitch, sem knobs. Não usar como pedal de efeito com controles. |
| `boss grey 2.png` | 2 | Duas posições superiores. |
| `boss grey 2_nobg.png` | 2 | Variante alternativa de duas posições; manter separada do arquivo sem sufixo. |
| `boss grey 3.png` | 3 | Dois knobs superiores e um central inferior. |
| `boss grey 3_nobg.png` | 3 | Variante alternativa de três knobs, com composição visual semelhante. |
| `boss grey 4.png` | 4 | Quatro knobs alinhados. |
| `boss grey 5.png` | 5 | Três na primeira fila e dois na segunda. |
| `boss grey 6.png` | 6 | Duas filas de três knobs. |

As variantes `_nobg` não foram consideradas automaticamente superiores apenas pelo nome. O nome do arquivo não prova que todos os pixels de fundo sejam transparentes; é necessária medição da distribuição do canal alpha antes de escolher a versão de produção.

## Variantes coloridas de três knobs inspecionadas

| Cor / arquivo | Dimensões | SHA-256 |
|---|---:|---|
| Grey · `boss grey 3_nobg.png` | 864×1152 | `db459c468e127c6efc85cf9680fa521e2cbf04da331040bf3b77927bae6bebb8` |
| White · `boss white 3_nobg.png` | 864×1152 | `e8b582732d2b40d86ad20149f6a9b1ad3854a6904c12b7a33ff001385f910fe6` |
| Orange · `boss orange 3.png` | 896×1200 | `9fe455000cea05cbe2110f9c26535508aba8b84306fbd4a911a2acc90f6111d1` |
| Yellow · `boss yellow 3.png` | 896×1200 | `4ce1f8c787206d3f0a653b32824a2c42b4854efce9cbf458c492a03ca9857907` |
| Purple · `boss purple 3_nobg.png` | 864×1152 | `d4e50c1c66be2d02e37ad7fa621f342a4074ba8dcb283754c73f0e8f894cd50e` |
| Pink · `boss pink 3.png` | 896×1200 | `bae00e6c14ee615f7dee128e6605632c71b67c78b9da2da9d258020c4e75a439` |
| Hot pink · `boss hot pink 3.png` | 864×1152 | `4ca8dc0d6c8f53438587c061eb8e0e73fe7145a12bd6777021129c0d18fe00c4` |
| Red · `boss red 3.png` | 864×1152 | `3aabc5e07106bd93da7a54b0975db20a9ebb53bc5ab0bc4ee42e4b67cee93bd2` |

Todos os oito PNGs acima usam IHDR color type 6 (RGBA), bit depth 8. Isso confirma que o formato suporta canal alpha; não quantifica pixels totalmente transparentes, semitransparentes ou opacos. Os hashes foram calculados sobre os bytes completos dos arquivos do GitHub.

## Lacunas do conjunto de cores

- Não há `boss blue.png` nem `boss blue 3.png` no inbox desta branch.
- Não há `boss black.png` no inbox desta branch.
- A família verde disponível nesta leva contém `boss green 5.png` e `boss green 6.png`, não uma variante de três knobs.
- O asset verde de três knobs do inventário anterior permanece em quarentena por revisão de alpha; não promovê-lo sem resolver essa pendência.
- Há duas opções de três knobs rosa (`pink` e `hot pink`); nenhuma foi declarada canônica nesta auditoria.

## Relação com o código atual

`LoadPedalImage` continua apontando para os nomes antigos em `data/assets/pedals/colored/` e `data/assets/pedals/neutral/`. Os arquivos runtime ainda não existem nesses caminhos. Esta auditoria não cria cópias runtime e não muda o código, pois a paleta está incompleta e ainda falta validar a distribuição real do alpha e escolher variantes canônicas.

A seleção por categoria continua sendo apenas uma decisão visual da Studio View. As associações a equipamentos reais — Rangemaster, BOSS CH-1, Leslie 145 e o fallback GT-100 explicitamente aprovado — permanecem prioritárias e independentes das artes genéricas.

## Próximos passos seguros

1. Medir os pixels alpha das versões sem sufixo e `_nobg`, incluindo bordas e sombras, antes de escolher arquivos de produção.
2. Obter/confirmar as variantes azul e preta, além de uma verde aprovada, ou decidir manter fallback neutro quando uma cor não existir.
3. Definir uma variante canônica para pink versus hot pink.
4. Só então copiar os arquivos escolhidos para `data/assets/pedals/`, preservando os originais em `dev-assets/inbox/`, e atualizar manifest e caminhos do código na mesma alteração.
5. Não derivar o número de controles TSL do número de knobs ilustrados.

## Arquivos-fonte recuperados e alpha medido

Os dois ZIPs preservados em `/GT1 Pedalboard` foram materializados para auditoria local, sem modificar os originais:

- `boss color.zip`: 5.166.831 bytes; SHA-256 `c7b3cb9ae7916cd66016e05faa85cdd1eb29dbfa23c9367258bd65443bf82a79`. Contém sete PNGs de três knobs.
- `boss generico`: 5.748.340 bytes; SHA-256 `12ddcf415b0cb8ba527312ab8b519437225ae70d3776276632c7e4611270ba4d`. Contém seis PNGs neutros de dois, três e quatro knobs.

Os sete hashes SHA-256 das imagens coloridas conferem exatamente com o inventário anterior. A medição dos pixels RGBA confirma que seis cores têm entre 0,70% e 0,87% de pixels alpha parcial. O verde tem 46,18% de pixels alpha parcial e permanece excluído do runtime.

Os seis neutros têm entre 1,74% e 2,38% de pixels alpha parcial, compatível com bordas/sombras antialiasadas nesta inspeção; não apresentam o padrão extremo da arte verde. Os percentuais exatos de alpha transparente, opaco e parcial foram acrescentados ao manifesto.

**Integração:** os arquivos fonte foram recuperados e verificados, mas as cópias runtime ainda não foram adicionadas ao Git. Não alterar os caminhos de `LoadPedalImage` até que as cópias binárias exatas sejam incorporadas e verificadas no repositório. A lista de arquivos ausentes permanece documentada na auditoria de runtime.
