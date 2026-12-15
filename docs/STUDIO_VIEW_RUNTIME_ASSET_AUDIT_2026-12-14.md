# Auditoria estática da Studio View e dos assets de runtime — 2026-12-14

## Escopo

- Repositório: `axisogai/GT1-Tone-Studio`.
- Branch: `feature/pedal-color-coding`.
- HEAD auditado: `73e934e43dcfee05e05cc9b17d0850d9e1f463bd`.
- Auditoria somente de leitura sobre a árvore Git, manifestos, `StudioViewViewModel.cs`, `MainWindow.xaml` e `GT1.Editor.App.csproj`.
- Não houve execução WPF, build local, alteração de preset ou comunicação com hardware.
- Os arquivos `GRAPH_REPORT.md` e `graph.json` não foram encontrados na árvore recursiva desta branch.

## Consistência do manifesto de equipamentos

- `real-equipment-manifest.v1.json`: 42 registros de asset.
- `packagedAssetIds`: 13 IDs.
- Os 13 IDs apontam para registros existentes e os 13 `runtimePath` correspondentes existem na árvore Git.
- Os arquivos runtime específicos confirmados incluem:
  - `data/assets/pedals/boosters/rangemaster.png`
  - `data/assets/pedals/boss/boss-ch1.png`
  - `data/assets/pedals/rotary/leslie-145.png`
  - `data/assets/pedals/processors/boss-gt100.png`
  - os assets BOSS BF-3, CS-3, DS-1, NS-2, PH-3, RV-6, SL-20, TE-2, TR-2 e VB-2.
- O projeto WPF inclui `../../data/assets/pedals/**/*.png` como conteúdo de runtime; portanto, os quatro arquivos específicos acima estão abrangidos pelo padrão de empacotamento.

## Problema encontrado: fallbacks genéricos sem arquivos runtime

`LoadPedalImage` ainda contém oito caminhos de fallback por cor. Nenhum dos oito arquivos existe atualmente na árvore `data/assets/pedals/` desta branch:

- `colored/boss blue.png`
- `colored/boss yellow.png`
- `colored/boss orange.png`
- `colored/boss pink.png`
- `colored/boss purple.png`
- `colored/boss black.png`
- `neutral/BackgroundEraser_20261207_073945313.png`
- `neutral/BackgroundEraser_20261207_073512031.png`

O método verifica `File.Exists` antes de carregar a imagem e, nesses casos, retorna `null`. Assim, a projeção de cor/categoria continua disponível, mas o cartão fica sem miniatura genérica. Não há exceção esperada por esse caminho ausente.

Esses nomes correspondem ao conjunto genérico antigo descrito em `generic-pedal-assets.v1.json`, mas os arquivos correspondentes não estão presentes no pacote desta branch. Os novos PNGs em `dev-assets/inbox/` não foram ligados ao runtime: ainda são material de entrada e precisam de auditoria própria. Não usar arquivos de inbox diretamente em runtime.

## Layout da ilustração GT-100

- A propriedade `IsGt100Illustration` é usada por um DataTrigger no cartão selecionado e por um DataTrigger nos cartões da lista.
- Cartão selecionado: imagem de 146×82 dentro de uma coluna de 156 unidades.
- Cartões da lista: imagem de 150×84 dentro de uma área interna de aproximadamente 170 unidades (cartão de 190 com padding 10).
- As dimensões declaradas cabem nos respectivos contêineres, sem evidência estática de estouro horizontal.
- Isso é uma verificação de medidas no XAML, não substitui renderização visual em WPF.

## Mapeamentos específicos conferidos no código

- OD/DS · Treble Boost → `boosters/rangemaster.png`.
- FX1/FX2 · Chorus → `boss/boss-ch1.png`; a condição não atribui o CH-1 ao módulo dedicado `Chorus`.
- ROTARY → `rotary/leslie-145.png`.
- SUB DELAY e somente a lista aprovada pelo proprietário → `processors/boss-gt100.png`.
- O helper do fallback GT-100 continua limitado aos nomes aprovados e aos módulos declarados. A associação de Compressor dedicado permanece sem IDs numéricos verificados.

## Inventário do inbox e duplicatas exatas

A árvore Git contém 134 PNGs em `dev-assets/inbox/`, totalizando 105.764.271 bytes. Esse número inclui material de várias etapas de upload; não deve ser interpretado como 134 imagens novas nem como 134 assets aprovados.

Foram encontrados 130 Git blob SHA-1 distintos e quatro grupos de nomes com conteúdo binário idêntico:

| Arquivos | SHA-1 do blob Git |
|---|---|
| `Marshall 1959 · entrada I vetorial.png` / `Marshall 1959 · entradas I+II vetorial.png` | `39618c4b0327dd9a7dcbbc3174ceff76bc208c16` |
| `VOX AC-30TB · drive vetorial.png` / `VOX AC-30TB · lead vetorial.png` | `d014ae4ee5276478cb7441f5c9c10a2c9970f749` |
| `Vox - Modded V847 vectorial.png` / `Vox V846.png` | `02b219871f08c5431685cfc637f30bc78b56e7f2` |
| `boss eq7.png` / `boss ge7.png` | `b37fa17877cec4faea60dd4bb6177e109f043eec` |

O SHA-1 aqui é o identificador do objeto blob Git, não um SHA-256 calculado separadamente. Nomes diferentes não devem ser tratados como artes distintas quando apontam para o mesmo blob.

## CI e limites

- O commit `73e934e43dcfee05e05cc9b17d0850d9e1f463bd` tem CI confirmado como bem-sucedido: run `49358840937`, job `build-and-test`, etapas `Restore`, `Build` e `Test` concluídas com sucesso.
- O commit documental desta auditoria não tem run associado; não houve alteração de código neste commit.
- Nenhum teste de renderização WPF foi executado nesta auditoria.
- A integridade estrutural, os pixels, a distribuição do alpha, o recorte visual, as licenças e a procedência dos 134 PNGs do inbox não foram auditados em conjunto nesta etapa.

## Próximas ações seguras

1. Auditar o lote de PNGs de entrada antes de promover qualquer variante genérica.
2. Selecionar as variantes genéricas por cor e quantidade visual de knobs sem associar modelos reais nem inferir quantidade de parâmetros GT-1.
3. Restaurar os oito fallbacks antigos apenas quando houver cópias aprovadas, com hash e metadados verificados; caso contrário, manter a miniatura ausente em vez de apontar para arquivos inexistentes.
4. Adicionar testes de regressão para seleção de imagem e layout quando a arquitetura de testes WPF estiver definida.
5. Manter `main` intacta e o PR #1 em Draft, sem merge.


## Aditivo — verificação dos ZIPs genéricos da Biblioteca (2026-12-14)

Esta seção complementa e atualiza o escopo de auditoria descrito acima. O HEAD desta verificação é `0aaa8415841d4442004ce155a98a6230e23e0011`; a seção original registra o HEAD anterior e permanece como histórico.

### Recuperação e integridade das fontes

Os dois arquivos ZIP preservados na Biblioteca foram materializados em cópias de trabalho temporárias, sem modificar os originais:

| Arquivo | Tamanho | SHA-256 | Resultado |
|---|---:|---|---|
| `boss color.zip` | 5.166.831 bytes | `c7b3cb9ae7916cd66016e05faa85cdd1eb29dbfa23c9367258bd65443bf82a79` | Conferido |
| `boss generico` | 5.748.340 bytes | `12ddcf415b0cb8ba527312ab8b519437225ae70d3776276632c7e4611270ba4d` | Conferido |

Os hashes calculados sobre os bytes recuperados coincidem com os valores do inventário `generic-pedal-assets.v1.json`. Os arquivos ZIP abriram sem erro e os conteúdos listados coincidem com os 7 PNGs coloridos e 6 PNGs neutros documentados.

### Decisão de qualidade e uso

- Seis variantes coloridas (preto, azul, laranja, rosa, roxo e amarelo) permanecem aprovadas para uso ilustrativo conforme o inventário.
- A variante verde permanece excluída do runtime até correção derivada e auditoria independente; o original não deve ser alterado.
- As seis variantes neutras foram confirmadas no ZIP. Seus estilos de 2, 3 e 4 knobs são exclusivamente visuais.
- A variante neutra branca de três knobs continua sendo a opção ilustrativa provisória para Booster, sem associação a modelo real.
- Nenhuma quantidade de knobs ilustrados deve ser interpretada como quantidade de parâmetros da GT-1.
- Os arquivos runtime ainda não foram adicionados. Os oito caminhos genéricos antigos em `StudioViewViewModel.LoadPedalImage` continuam sem arquivos correspondentes; a ausência de miniatura permanece até a promoção controlada das cópias aprovadas.

### Empacotamento

O `GT1.Editor.App.csproj` inclui `../../data/assets/pedals/**/*.png` como conteúdo com cópia para a saída. Assim, os diretórios `colored/` e `neutral/` serão incluídos automaticamente quando as cópias auditadas forem adicionadas sob `data/assets/pedals/`; não é necessário ampliar o glob do projeto.

### Estado de CI e referências

- Branch auditada: `feature/pedal-color-coding`.
- HEAD de código auditado: `0aaa8415841d4442004ce155a98a6230e23e0011`.
- CI associado a esse HEAD: run `49375286284`, job `build-and-test`; Restore, Build e Test concluídos com sucesso.
- O commit documental que registra este aditivo não altera código; não foi usado como evidência adicional de build.
- `main` permanece em `37f95d4f8e8ee3f18e5b00595f17ebfbe6cdd54a`.
- Nenhum arquivo runtime foi adicionado nesta etapa; nenhum preset ou hardware foi acessado.


## Aditivo — inspeção visual do lote genérico (2026-12-14)

As 13 imagens dos dois ZIPs foram abertas em uma folha de contato e conferidas individualmente quanto à cor do corpo e à quantidade visual de knobs. A contagem abaixo descreve somente a ilustração.

### Variantes coloridas

| Arquivo | Cor | Knobs visíveis | Decisão |
|---|---|---:|---|
| `boss black.png` | Preto | 3 | Auditado |
| `boss blue.png` | Azul | 3 | Auditado |
| `boss green.png` | Verde | 3 | Quarentena por alpha |
| `boss orange.png` | Laranja | 3 | Auditado |
| `boss pink.png` | Rosa | 3 | Auditado |
| `boss purple.png` | Roxo | 3 | Auditado |
| `boss yellow.png` | Amarelo | 3 | Auditado |

### Variantes neutras

| Arquivo | Corpo | Knobs visíveis | Uso no mapeamento atual |
|---|---|---:|---|
| `BackgroundEraser_20261207_073405464.png` | Cinza | 2 | Reservado |
| `BackgroundEraser_20261207_073512031.png` | Branco | 3 | Booster ilustrativo |
| `BackgroundEraser_20261207_073602422.png` | Cinza | 4 | Reservado |
| `BackgroundEraser_20261207_073628233.png` | Branco | 4 | Reservado |
| `BackgroundEraser_20261207_073647693.png` | Branco | 2 | Reservado |
| `BackgroundEraser_20261207_073945313.png` | Cinza | 3 | Phaser ilustrativo |

### Correspondência com o código

A seleção atual em `StudioViewViewModel.LoadPedalImage` solicita seis arquivos coloridos (preto, azul, amarelo, laranja, rosa e roxo) e duas variantes neutras (branca de três knobs para Booster e cinza de três knobs para Phaser). A variante verde não é solicitada. Os outros três PNGs neutros permanecem apenas inventariados, sem atribuição automática.

A inspeção visual confirma que a variante branca de três knobs é `BackgroundEraser_20261207_073512031.png` e que a cinza de três knobs é `BackgroundEraser_20261207_073945313.png`. Essa identificação não cria associação a pedais físicos nem altera a interpretação dos parâmetros da GT-1.

### Pendências preservadas

Os oito arquivos selecionados ainda não existem sob `data/assets/pedals/` no repositório. Nenhum fallback substituto foi inventado e nenhuma imagem foi promovida nesta etapa. A correção segura exige adicionar as cópias binárias originais auditadas e então validar o empacotamento no CI.
