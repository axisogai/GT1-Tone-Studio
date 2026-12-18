# Diagnóstico da escala da prévia Wah / Expression — 2026-12-18

## Causa raiz confirmada

A prévia sobrepunha uma imagem 2D da base (280 × 420 DIPs) a uma malha 3D no viewport (320 × 480 DIPs). A câmera WPF usa PerspectiveCamera.FieldOfView como campo de visão horizontal, não vertical.

A implementação anterior calculava WorldHalfHeight diretamente a partir de 45° como se esse ângulo fosse vertical. Para um viewport retrato com aspecto 320/480, isso fazia a malha 3D ocupar apenas aproximadamente 58,33% da largura e da altura esperadas. A base 2D, por sua vez, permanecia em 280 × 420 DIPs. O resultado visual era o topo cerca de 1/3 menor que a base, aparentando transparência/encaixe incorreto.

Referência oficial: Microsoft Learn, propriedade PerspectiveCamera.FieldOfView, que define o campo de visão horizontal:
https://learn.microsoft.com/pt-br/dotnet/api/system.windows.media.media3d.perspectivecamera.fieldofview?view=windowsdesktop-10.0

## Correção geométrica

Para distância da câmera 3, FOV horizontal 45° e viewport 320 × 480:

- meia largura do frustum: 3 × tan(22,5°) = 1,2426406871;
- meia altura do frustum: meia largura / (320/480) = 1,8639610307;
- escala do canvas: 0,875;
- meia largura da malha: 1,0873106012;
- meia altura da malha: 1,6309659018.

A malha foi ajustada para essas dimensões. A projeção Y do pivô agora usa a mesma meia altura corrigida. A base permanece 280 × 420; o topo passa a ocupar a mesma área de canvas projetada (280 × 420), sem ampliação arbitrária do PNG nem distorção independente.

## Auditoria dos PNGs

Foi adicionado tools/AssetAudit/inspect-layered-pedal-alpha.py e a etapa correspondente no workflow Windows Preview Package. O script decodifica PNG RGBA, mede pixels opacos, caixa delimitadora e maior componente conectado.

Resultados relevantes (caixa de pixels com alpha >= 250; canvas 832 × 1248 em todos os pares):

| Modelo | Base (L×A) | Topo (L×A) | Razão topo/base |
|---|---:|---:|---:|
| RMC | 462 × 1008 | 387 × 896 | 0,838 × 0,889 |
| Cry Baby | 461 × 1040 | 401 × 917 | 0,870 × 0,882 |
| VOX | 462 × 1008 | 388 × 911 | 0,840 × 0,904 |
| BOSS Expression | 455 × 1123 | 394 × 1097 | 0,866 × 0,977 |
| Colorsound | 713 × 1117 | 657 × 963 | 0,921 × 0,862 |
| BOSS Wah 2 | 552 × 1165 | 536 × 1164 | 0,971 × 0,999 |
| Boomerang | 506 × 1135 | 509 × 1123 | 1,006 × 0,989 |
| POD XT | 492 × 1180 | 493 × 1185 | 1,002 × 1,004 |

As contagens de pixels parcialmente transparentes (alpha 1–254) são pequenas em relação aos pixels totalmente opacos. No RMC, por exemplo, há 324.172 pixels com alpha 255 no topo e 4.462 pixels com alpha parcial. Portanto, a hipótese de que todo o topo esteja globalmente semitransparente não é sustentada pelos dados dos PNGs. A escala errada da malha 3D é a causa confirmada do topo parecer reduzido na captura.

As diferenças de silhueta entre cada par são próprias dos arquivos enviados; não foram corrigidas por redimensionamento ou edição destrutiva dos originais. A correção atual resolve o erro global da projeção. Ajustes individuais de pivô/encaixe continuam pendentes de inspeção visual no Windows.

## Estado e validação

- PNGs originais e cópias de preview preservados.
- Nenhum asset promovido para runtime/Studio View.
- Base continua fixa; somente o topo recebe rotação no eixo X.
- Geometria da malha e conversão do pivô corrigidas para o FOV horizontal real do WPF.
- Testes unitários cobrem frustum, escala do canvas, coordenadas do pivô e entradas inválidas.
- CI Windows run 50312140242 (commit de código 7b7596941ac71426f52ae9368cb8a3db52976222): auditoria dos PNGs, build, publish e empacotamento concluídos com sucesso; 230/230 testes aprovados (4 avisos preexistentes do analisador xUnit, 0 erros). Artifact ID 17233827872; SHA-256 35f52d555f6b19bdc87fd02f3082dea0dd434ca21056589aa2e176a45dd3cbe3.
- Ainda é necessário validar visualmente os oito modelos nas posições 0, 50 e 100 no Windows. Não conectar nem gravar na GT-1.


## Ajustes após as capturas de 18/12

As capturas nas posições 50 e 100 confirmaram que a base ainda aparecia visualmente através da plataforma. A causa do material foi corrigida: a textura do topo usava EmissiveMaterial, cujo resultado é emissivo/aditivo; a renderização foi trocada para DiffuseMaterial com AmbientLight branco, mantendo o canal alpha original do PNG apenas nas áreas realmente transparentes.

O pivô anterior (10% da altura do canvas) foi substituído por pivôs individuais estimados a partir da caixa opaca de cada plataforma, posicionados em aproximadamente 40% da área visível do topo:
- Cry Baby: 43,7% do canvas;
- RMC: 42,8%;
- VOX: 41,9%;
- Colorsound: 41,5%;
- BOSS Wah 2: 40,4%.

O topo dos cinco wahs recebe ainda um deslocamento inicial de 20 pixels para cima no canvas-fonte, sem editar os PNGs. Esse deslocamento é aplicado após a rotação, mantendo a articulação no ponto relativo definido. Pedais de expressão permanecem sem alteração de pivô/offset porque a solicitação atual se refere aos wahs.

Os testes de projeção agora também cobrem conversão do deslocamento vertical e rejeição de valores não finitos. O ajuste ainda requer validação visual Windows nas posições 0, 50 e 100; não promover assets para runtime antes dessa validação.
