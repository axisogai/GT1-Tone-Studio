# Referência de equivalência — pedais BOSS e efeitos da GT-1

## Objetivo

Registrar a tabela de referência fornecida pelo proprietário do projeto e relacionar, quando existir, o identificador de uma imagem real de pedal já inventariada no Git. A tabela é uma referência de navegação do catálogo; não é um decodificador de parâmetros nem prova universal de modelagem eletrônica/circuital.

## Fonte adotada

- GT-1 Parameter Guide: https://static.roland.com/assets/media/pdf/GT-1_parameter_eng02_W.pdf
- GT-001 Reference / Parameter Guide: https://static.roland.com/assets/media/pdf/GT-001_r_e01W.pdf
- Página oficial BOSS GT-1: https://www.boss.info/pt-pt/products/gt-1/

A relação pedal → nome de efeito foi preservada conforme a referência enviada pelo proprietário. O campo `associationType` distingue nome/efeito coincidente, associação funcional e referência fornecida pelo proprietário. Essa distinção não altera a tabela de consulta solicitada.

## Dados estruturados

A lista completa e legível por máquina está em `data/catalog/boss-gt1-equivalences.v1.json`.

Ela registra:
- nome do pedal BOSS ou equipamento de referência;
- nome do efeito conforme a tabela fornecida para a GT-1;
- bloco/categoria da GT-1;
- descrição resumida;
- tipo de associação;
- identificador de asset real, quando existe;
- estado da imagem e candidatos que permanecem no inbox.
- nome do arquivo candidato no inbox, exibido separadamente do asset de runtime e validado como nome simples de PNG.

## Distinções confirmadas pelo proprietário — 2026-12-13

As associações abaixo foram separadas no catálogo para evitar a ambiguidade da entrada combinada anterior:

| Equipamento de referência | Efeito GT-1 | Arquivo de imagem indicado | Estado |
|---|---|---|---|
| BOSS PS-5 Super Shifter | PITCH SHIFTER | `Boss ps5.png` | Inbox; auditoria pendente |
| BOSS PS-6 Harmonist | HARMONIST | `boss ps6_nobg.png` | Inbox; auditoria pendente |
| BOSS CH-1 Super Chorus | CHORUS | `Boss ch1.png` | Inbox; auditoria pendente |
| Roland RE-201 Space Echo | DELAY (TAPE) | `Roland - RE-101 Space Echo vectorial.png` | Referência visual escolhida; auditoria pendente |

Para o RE-201, foi escolhida a ilustração do Roland RE-101 como representação visual. Isso é uma escolha de referência visual, não uma afirmação de que os dois equipamentos sejam o mesmo modelo.

O BOSS CS-3 permanece associado a BOSS COMP e sua ilustração aprovada para uso ilustrativo é `boss-cs3.png`. A semelhança/identidade dos controles da ilustração não autoriza inferir quantidade, ordem ou significado dos parâmetros internos da GT-1.

Essas imagens candidatas continuam no inbox e não são carregadas pela aplicação. Só poderão virar assets de runtime após auditoria visual/técnica e aprovação.

## Imagens encontradas no Git

### Assets reais já presentes no manifesto de equipamentos

| Pedal | Asset ID | Arquivo |
|---|---|---|
| BOSS OD-1 | `real-boss-od1` | `BOSS OD-1 vetorial.webp` |
| BOSS OD-2 | `real-boss-od2` | `BOSS OD-2 vetorial.webp` |
| BOSS BD-2 | `real-boss-bd2` | `BOSS BD-2 vetorial.webp` |
| BOSS CS-3 | `real-boss-cs3` | `BOSS CS-3 vetorial.webp` |
| BOSS MT-2 | `real-boss-mt2` | `BOSS MT-2 vetorial.webp` |

Esses IDs apontam para os assets reais já inventariados. A aprovação visual permanece pendente no manifesto; portanto, esta referência não os torna automaticamente selecionáveis na aplicação.

### Imagens BOSS adicionais no inbox

A branch `feature/pedal-color-coding`, em `dev-assets/inbox/`, contém candidatos para DS-1, BF-3, NS-2, PH-3, RV-6, SL-2, TE-2, TR-2 e VB-2. Eles foram relacionados no JSON como candidatos inbox-only. Não foram movidos para o manifesto runtime nem promovidos a assets aprovados.

## Regras de integração

1. A tabela pode ser usada na interface como consulta cruzada entre pedal e nome do efeito da GT-1.
2. A seleção do pedal real deve depender de associação visual aprovada; até lá, manter o fallback genérico.
3. Não converter nomes de pedais em IDs numéricos de parâmetros ou tipos TSL.
4. Não inferir a quantidade ou posição de knobs a partir do pedal real.
5. Não modificar presets, bytes TSL ou comunicação com a pedaleira.
6. Não promover imagens do inbox sem auditoria visual e metadados.
7. A branch de trabalho continua isolada; não fazer merge em `main` sem autorização.

## Estado

- Referência estruturada criada.
- Cinco assets reais BOSS existentes relacionados por ID.
- Nove imagens adicionais do inbox relacionadas como candidatas.
- Nenhuma imagem foi alterada ou movida.
- Nenhuma associação visual foi aprovada automaticamente.
- Nenhuma alteração em presets ou hardware.
