# Pipeline de assets visuais — GT-1 Tone Studio

## Fonte e inventário

A fonte inicial é a pasta Dropbox `/GT1`. O inventário versionado está em `data/assets/asset-manifest.v1.json`.

O levantamento encontrou 38 imagens:
- 18 amplificadores/cabeçotes;
- 18 pedais e processadores;
- 2 pedais de expressão.

O inventário registra o nome e caminho original de cada arquivo. Dimensões, transparência, vista e associação a efeitos GT-1 permanecem explicitamente pendentes até inspeção do conteúdo de cada imagem.

## Regras de preservação

1. Os arquivos recebidos são originais de referência e não devem ser sobrescritos.
2. Não recortar, redesenhar, achatar, remover fundo ou alterar proporções do original.
3. Qualquer versão otimizada deve ser derivada em arquivo separado, mantendo vínculo com o original.
4. Não deduzir que um equipamento físico corresponde diretamente a um tipo de efeito do GT-1.
5. A associação entre asset e bloco/efeito do GT-1 exige evidência no catálogo oficial e revisão visual.
6. Metadados não verificados devem permanecer nulos; não preencher dimensões, alpha ou vista por suposição.

## Etapas de auditoria por arquivo

- Obter dimensões em pixels e formato real.
- Verificar canal alpha e presença de fundo/transparência.
- Identificar vista (frontal, superior, perspectiva ou outra).
- Medir margens transparentes e área útil do equipamento.
- Confirmar legibilidade de inscrições, controles, conectores e escala.
- Definir regra de enquadramento sem deformar a imagem.
- Registrar checksum SHA-256 para detectar alterações do original.
- Aprovar separadamente o uso na Studio View.

## Registro de associações

As associações entre assets e blocos/tipos da GT-1 serão registradas separadamente em `data/assets/visual-bindings.v1.json`. O arquivo começa intencionalmente com `bindings: []`: nenhum dos 38 vetores foi aprovado como correspondência exata ou ilustrativa. A aplicação deve usar os fallbacks genéricos até que cada vínculo seja revisado e aprovado.

## Integração prevista

Signal Chain e Studio View devem consumir o mesmo modelo de preset/efeito. A associação visual será um metadado de apresentação, nunca uma segunda fonte de estado ou parâmetro.

Um asset pode ilustrar um equipamento de referência na Studio View, mas o estado, os parâmetros e o tipo efetivamente selecionado continuam vindo do modelo semântico do GT-1. Não se deve apresentar um amplificador real como se fosse um modelo selecionável do GT-1 sem correspondência confirmada.

## Estado atual

- Inventário de nomes e categorias: concluído a partir da listagem da pasta.
- Auditoria de pixels/transparência/margens: pendente.
- Mapeamento para tipos do GT-1: pendente.
- Cópias otimizadas para UI: não iniciadas.
- Integração WPF/Studio View: não iniciada.

Nenhum arquivo de preset ou equipamento foi alterado e nenhuma comunicação com o hardware foi realizada.
