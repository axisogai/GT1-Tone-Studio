# Teste manual — prévia de camadas Wah / Expression — 2026-12-16

## Preparação
1. Baixe o artefato Windows x64 mais recente na execução do GitHub Actions indicada na conversa.
2. Extraia o ZIP em uma pasta nova, sem sobrescrever a versão anterior.
3. Abra `GT1-Tone-Studio.exe`.
4. Não conecte a GT-1 para este teste. A aba é uma prévia local, sem comunicação com hardware.

## Roteiro
1. Abra a aba **Pedais Wah / Expression**.
2. Selecione, um por vez: Cry Baby, RMC Real McCoy, VOX V846, Colorsound, BOSS Wah 2, Boomerang, POD XT e BOSS Expression.
3. Para cada par, mova `PEDAL POS` até 0, 50 e 100.
4. Confirme que:
   - a base permanece imóvel;
   - o topo aparece por cima da base;
   - somente o topo se inclina em profundidade, em torno do eixo horizontal da dobradiça;
   - o topo não gira no próprio plano (sem rotação horizontal/diagonal da imagem);
   - a proporção das duas camadas não muda;
   - a imagem não fica cortada nas extremidades durante o curso;
   - o pivô permanece no eixo da dobradiça; sua posição ainda é provisória e deve ser calibrada por modelo;
   - o topo não encobre incorretamente o switch nem deixa de tocar a região de acionamento;
   - logos e inscrições da base permanecem visíveis quando deveriam;
   - a perspectiva não desloca o topo lateralmente nem altera sua largura por escala independente.

## Valores esperados
| PEDAL POS | Inclinação exibida |
|---:|---:|
| 0 | -15° |
| 50 | 0° |
| 100 | +15° |

A rotação atual usa um pivô inicial provisório em 50% da largura e 10% da altura. Ele não é uma calibração final; a avaliação visual serve justamente para determinar o ajuste individual de cada modelo.

## Registro do resultado
- Anote quais modelos parecem corretos e quais precisam de ajuste.
- Se houver erro de alinhamento, envie uma captura da aba com o modelo selecionado e a posição 0, 50 ou 100 visível.
- Priorize capturas em 0 e 100 para revelar problemas de dobradiça, escala e contato; 50 mostra o alinhamento neutro.

## Limites
- Este teste valida somente a montagem visual.
- Não importa, altera, salva ou grava presets.
- Não carrega patches na GT-1 e não envia dados ao hardware.
- A conclusão deste teste não aprova automaticamente a associação de um equipamento real a um algoritmo GT-1.
