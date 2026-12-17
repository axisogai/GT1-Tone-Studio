# Intake de imagens Wah e Expression — 2026-12-16

## Origem e revisão

- Repositório: `axisogai/GT1-Tone-Studio`
- Branch: `feature/pedal-color-coding`
- Commit de upload: `1b64752962fb8e6214a167842b7fa09687c107ca` (`Add files via upload`)
- Pasta: `dev-assets/inbox/`
- O usuário informou que este lote contém imagens atualizadas com proporções corrigidas para pedais Wah e Expression.
- Os originais permanecem intactos e em área de intake; nenhum deles é referenciado em runtime.

## Auditoria técnica do cabeçalho PNG

As 14 imagens deste lote foram lidas como PNG. Todas têm **832 × 1248 px**, profundidade de 8 bits e tipo de cor PNG 6 (**RGBA**, com canal alpha). A razão do canvas é 2:3 em todos os arquivos. Uma segunda leitura estrutural percorreu todos os chunks de cada PNG: os CRCs de todos os chunks conferem, todos terminam em IEND e não há bytes extras após o fim do arquivo. Isso confirma integridade estrutural, dimensões/canvas consistentes e canal alpha declarado, mas não prova por si só a proporção do objeto visível: margens transparentes e área útil ainda precisam de auditoria por pixels.

| Par | Arquivo | Bytes | Git blob SHA |
|---|---|---:|---|
| Boomerang — base | `boomerang base.png` | 1,348,045 | `af9c00dd6fea6092b4fc248b6b7dec56db8a66ee` |
| Boomerang — topo | `boomerang topo.png` | 884,120 | `af76ddf37f39ac7be6e756b3bdcb173f548036d2` |
| BOSS Wah 2 — base | `boss wah 2 base.png` | 1,980,701 | `cf3bef38c9300b1dc71260f247b268828abdfd87` |
| BOSS Wah 2 — topo | `boss wah 2 topo.png` | 1,860,718 | `7db51c50506aa1037e51a00f6cf0e4e0ce1637fa` |
| Colorsound — base | `colorsound base.png` | 1,052,436 | `1b4f3fb010a7035193c61447a9b75e71ea545c5c` |
| Colorsound — topo | `colorsound topo.png` | 744,417 | `9d01acc76177ac4e2b03d2c4ecaf24e8a2b30ad2` |
| Cry Baby — base | `cry baby base.png` | 1,007,997 | `8624be970734e84c416d3bd6cd14ec8bbb69459b` |
| Cry Baby — topo | `cry baby topo.png` | 413,396 | `b481f76923d16781c5f56407c47070f637b76002` |
| POD XT — base | `pod xt base.png` | 1,322,755 | `89c74bf967d4cce121b61eb982565831c043c942` |
| POD XT — topo | `pod xt topo.png` | 2,217,980 | `af2e81cab013e0c7c8d96fec1de8839f292da200` |
| RMC — base | `rmc base.png` | 1,159,897 | `13210909b2bf386dd3db000370ac4dd9070cec10` |
| RMC — topo | `rmc topo.png` | 417,590 | `333df1064b5d70816e252b02980449f4c0534514` |
| Vox — base | `vox base.png` | 1,386,111 | `5e12de0f3bde85c85bc9e2d5c966ae7c5a897124` |
| Vox — topo | `vox topo.png` | 480,637 | `f1474114202dab2fe7032ba1ed88a0cc61a7dc86` |

## Referências de Expression já existentes no inbox

| Arquivo | Dimensões | Cor PNG | Git blob SHA |
|---|---:|---|---|
| `boss expressao base_transparent.png` | 832 × 1248 | RGBA 8-bit | `115494005b6c0e0e1bef0765ca5e68bd662e3e63` |
| `boss expressao topo_transparent.png` | 832 × 1248 | RGBA 8-bit | `e3d855630d7a87e94cb1e23d14060c1f0f0589e7` |
| `boss expressao.png` (versão anterior) | 848 × 1264 | RGBA 8-bit | `9c30220f3605e0410ccbddf25215d26c2f5d960d` |

As duas imagens `boss expressao ..._transparent` usam o mesmo canvas 832 × 1248 do novo lote. A imagem única `boss expressao.png` é uma versão anterior e não deve substituir o par separado base/topo.

## Manifesto de intake

O inventário de máquina correspondente foi criado em `dev-assets/inbox/layered-pedal-intake.v1.json`. Ele registra os pares, categorias provisórias, dimensões comuns, formato RGBA, validação CRC e IDs imutáveis dos blobs Git. Todos os pares permanecem `unreviewed` e `runtimeEnabled: false`; Boomerang e POD XT permanecem sem categoria atribuída para evitar inferência de função.

## Revisão visual preliminar

As sete montagens novas (Boomerang, BOSS Wah 2, Colorsound, Cry Baby, POD XT, RMC e Vox) e o par BOSS Expression já existente foram abertas individualmente em prévia. As camadas estão centralizadas no canvas compartilhado; não foi observado, nessa escala, um desalinhamento grosseiro ou uma inversão de identidade entre base e topo. A leitura visual confirma a separação funcional pretendida: a base contém o corpo/mecanismo e o topo contém a superfície de apoio/treadle. Boomerang e POD XT foram classificados provisoriamente como pedais treadle/expressão para fins de intake, sem atribuir um efeito GT-1 ou afirmar um modelo específico além do rótulo dos arquivos.

Esta revisão não substitui composição real em camadas. Ainda é necessário medir a área não transparente, verificar o eixo de articulação e a zona de contato, testar a sobreposição no WPF e obter validação visual do usuário antes de promover as imagens.

## Contrato de movimento já definido para o Studio View

- A base permanece fixa; somente a camada superior/treadle se move, renderizada acima da base.
- O parâmetro `PEDAL POS` controla a posição de 0 a 100.
- O movimento é uma inclinação em profundidade sobre um eixo horizontal transversal à largura do pedal. Não se deve girar a imagem no próprio plano (eixo Z), pois isso produz rotação horizontal/diagonal incorreta.
- A prévia WPF usa um plano texturizado em `Viewport3D`, câmera em perspectiva e rotação 3D no eixo X; a textura preserva o canvas comum e a transparência do PNG.
- Curso visual provisório: -15° na posição 0, 0° na posição 50 e +15° na posição 100. A interpolação é linear e a entrada é limitada ao intervalo 0–100.
- O pivô atual (centro horizontal / 10% da altura) é inicial e não representa calibração mecânica final. Deve ser ajustado individualmente para o eixo real da dobradiça e para a zona de contato do topo com o switch da base.
- A implementação Core de `PedalTreadleMotion` e `PedalTreadleProjection`, com testes automatizados, representa o mapeamento de posição/ângulo e o pivô no plano de perspectiva. A composição 3D WPF está ligada à bancada isolada de prévia; a calibração individual por imagem e a integração na Studio View de produção continuam pendentes.

## Prévia WPF isolada

Os oito pares (sete do lote novo e o par BOSS Expression existente) foram disponibilizados como cópias binárias em `data/assets/pedals/layered-preview/<modelo>/`; os blobs Git são os mesmos dos originais do inbox. O projeto já copia esses PNGs para a saída por meio do glob de assets de pedais.

A nova aba `Pedais Wah / Expression` permite selecionar cada par e testar `PEDAL POS` de 0 a 100. A base é desenhada primeiro e permanece fixa; o topo é desenhado por cima como plano texturizado em 3D, com canvas de 280 × 420 e inclinação em profundidade ao redor de um eixo horizontal (X). A rotação em perspectiva substitui a rotação plana da imagem. O pivô inicial permanece provisório (50% da largura, 10% da altura) e a aba declara essa limitação. A antiga animação decorativa que girava o pedal inteiro na Studio View foi removida para não representar movimento mecânico incorreto.

Esta aba é uma bancada de revisão de assets: não seleciona efeitos, não altera presets, não escreve na GT-1 e não significa que os pares já foram aprovados para a Studio View de produção.

A implementação WPF passou Restore, Build e Test e gerou o pacote Windows x64 no GitHub Actions run `49713366029` (commit `1067053ca0a36c463884c34b0def5c5a44765212`). O procedimento de validação manual está em `docs/WINDOWS_PEDAL_LAYER_PREVIEW_TEST_2026-12-16.md`.

## Regras para a próxima etapa

1. Tratar cada par base/topo como uma montagem de duas camadas, não como duas imagens completas sobrepostas.
2. Manter a base atrás e o topo à frente; ambos devem compartilhar o mesmo sistema de coordenadas do canvas.
3. Não redimensionar base e topo independentemente para “forçar” encaixe. Preservar proporções e usar uma escala comum; ajustar somente posicionamento/transformação documentada.
4. Verificar limites de pixels não transparentes, centro de contato, eixo/dobradiça e alinhamento antes de aprovar cada montagem.
5. Não inferir a identidade técnica do efeito GT-1 pelo nome ou aparência do equipamento.
6. Não promover estes arquivos para recursos de runtime até concluir inspeção visual, margens alpha, hash SHA-256 e revisão da montagem.
7. Nenhuma comunicação com a pedaleira ou gravação de preset é permitida nesta etapa.

## Estado

- Intake do lote: concluído.
- Dimensões, formato/canal alpha do cabeçalho e estrutura/CRC de todos os chunks: verificados.
- Área útil, margens transparentes e geometria real da montagem: pendentes.
- Prévia visual individual: concluída; sem defeito grosseiro de alinhamento observado.
- Medição da geometria, calibração do pivô/switch, teste de composição WPF e aprovação final: pendentes.
- Cópias de prévia WPF: adicionadas sob `data/assets/pedals/layered-preview/`; originais do inbox preservados.
- Integração na Studio View de produção e calibração individual: pendentes.
