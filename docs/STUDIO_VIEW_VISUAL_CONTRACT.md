# Contrato visual da Studio View

## Objetivo

Definir como a Studio View apresenta visualmente os blocos de um patch GT-1 usando os assets fornecidos pelo usuário, sem transformar imagens em dados de domínio e sem criar uma segunda fonte de estado.

## Princípio central

O modelo semântico do patch é a única fonte de verdade. Signal Chain e Studio View são projeções sincronizadas do mesmo documento de edição.

\`\`\`text
PresetDocument
  └── Patch / EffectBlock / ParameterValue
        ├── Signal Chain projection
        └── Studio View projection
              └── VisualAsset reference (presentation only)
\`\`\`

A referência a um asset nunca altera o tipo, os parâmetros, a ordem ou o estado de um bloco.

## Três identidades que não podem ser confundidas

1. **Bloco GT-1**: posição/categoria técnica existente no patch (por exemplo, PREAMP, OD/DS, FX1, DELAY).
2. **Tipo de efeito GT-1**: seleção real e documentada no bloco, obtida do preset/catalogo.
3. **Equipamento ilustrativo**: imagem de amplificador ou pedal real usada como representação visual aproximada ou decoração contextual.

Um equipamento ilustrativo não é um tipo GT-1. Por exemplo, uma imagem de um amplificador Bogner não autoriza afirmar que o patch selecionou um modelo Bogner na GT-1.

## Contrato de dados de apresentação

A implementação deve manter metadados visuais fora do objeto de domínio do efeito. Uma associação aprovada pode conter:

- \`assetId\`: ID estável do manifesto;
- \`targetBlockId\`: bloco GT-1 ao qual a associação se aplica, se houver evidência;
- \`targetEffectTypeId\`: tipo exato, se houver evidência;
- \`relationship\`: \`exact\`, \`illustrative\`, \`generic\` ou \`unassigned\`;
- \`approvalStatus\`: \`unreviewed\`, \`approved\` ou \`rejected\`;
- \`viewPreference\`: \`top\`, \`front\`, \`perspective\` ou \`any\`;
- \`sourceEvidence\`: referências documentais ou revisão humana que sustentam a associação.

Nenhum campo de associação deve ser preenchido por inferência baseada apenas no nome comercial do equipamento. Até haver revisão, os assets permanecem \`unassigned\`.

## Regras de apresentação

### Signal Chain

- Priorizar leitura rápida da ordem, nome real do bloco, tipo selecionado e estado ON/OFF.
- Usar ícone neutro ou miniatura aprovada; não exigir imagem real para todos os blocos.
- Selecionar um bloco abre seus parâmetros no painel de edição.
- Reordenar blocos só será permitido quando a semântica e as restrições reais do GT-1 forem conhecidas.

### Studio View

- Apresentar os equipamentos em uma composição de estúdio/pedalboard, mantendo ordem e conexões coerentes com o patch.
- Usar vista superior para pedais quando houver asset superior verificado; não converter uma vista frontal em top view por simples rotação ou deformação.
- Amplificadores e gabinetes devem ser exibidos como equipamento de referência em área própria, salvo associação exata aprovada.
- Cabos e conectores são elementos visuais. Não podem criar roteamento de áudio que não exista no modelo.
- Miniaturas devem preservar proporção, transparência e enquadramento do original.
- Ao selecionar um equipamento, abrir o mesmo bloco/efeito e o mesmo painel de parâmetros usados pela Signal Chain.

## Estados visuais

| Estado semântico | Apresentação |
|---|---|
| Bloco ligado | destaque visual discreto + rótulo ON |
| Bloco desligado | aparência atenuada + rótulo OFF |
| Bloco selecionado | contorno/foco de seleção |
| Asset não aprovado | ícone neutro; não usar como imagem final |
| Tipo GT-1 desconhecido | nome bruto/identificador disponível, sem inventar rótulo |
| Asset ausente | fallback vetorial neutro e estável |

A cor nunca deve ser o único indicador de ON/OFF ou seleção; sempre manter texto/ícone acessível.

## Comportamento e sincronização

- Um único \`PatchDocument\` alimenta ambas as vistas.
- Ambas compartilham o mesmo \`SelectedBlockId\`.
- Alterações de parâmetros passam pelos mesmos comandos e validações de domínio.
- A troca de vista não pode recriar o documento nem perder seleção, edição pendente ou undo/redo.
- A Studio View não pode gravar parâmetros em propriedades visuais locais.
- Imagens são carregadas por \`assetId\` via serviço de assets; ViewModels não constroem caminhos arbitrários.
- Falha de imagem não pode impedir abrir ou editar o preset.

## Escopo de interação da primeira versão

Incluído:
- alternar Signal Chain / Studio View;
- selecionar bloco em qualquer vista;
- abrir o painel comum de parâmetros;
- refletir ON/OFF e valores atuais;
- zoom/ajuste da composição sem alterar escala relativa dos assets.

Adiado até haver modelo e testes:
- arrastar para reordenar;
- simulação de cabos/roteamento;
- edição de conectores;
- importação de novos assets pela interface;
- comunicação com hardware.

## Critérios de aceitação

1. Selecionar um bloco na Signal Chain seleciona o mesmo bloco na Studio View.
2. Selecionar um equipamento na Studio View seleciona o mesmo bloco na Signal Chain.
3. Alterar um parâmetro pelo painel comum atualiza ambas as vistas.
4. Alternar vistas preserva documento, seleção e alterações pendentes.
5. Um asset não aprovado nunca é apresentado como correspondência exata.
6. Asset ausente/corrompido não impede abrir o preset.
7. Os arquivos PNG originais nunca são modificados.
8. Nenhuma interação visual envia dados ao hardware.

## Estado

Especificação documental inicial. A implementação WPF, o carregamento real de imagens e os testes de sincronização ainda não existem. O contrato deve ser implementado após o domínio de preset/blocos estar estável.
