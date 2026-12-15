# Validação da prévia Windows — 2026-12-15

## Artefato

- Repositório: `axisogai/GT1-Tone-Studio`.
- Branch: `feature/pedal-color-coding`.
- Commit empacotado: `bed410c23f40c238f3c6424e4140e0376da7eb8d`.
- Workflow: [Windows Preview Package](https://github.com/axisogai/GT1-Tone-Studio/actions/runs/49613742218).
- Resultado: Restore, Build, Test, Publish self-contained Windows x64, criação do ZIP e upload concluídos com sucesso.
- Arquivo: `GT1-Tone-Studio-Windows-x64-preview.zip`.
- Tamanho do ZIP: 78.745.495 bytes.
- SHA-256 do ZIP entregue: `edb049aa93a70a4582350a46f32adcd62a8a6ab8f0b5e9a219d746c655d08ec1`.
- Integridade: `ZipFile.testzip()` sem erro; 436 entradas; executável presente em `GT1-Tone-Studio/GT1-Tone-Studio.exe`.
- O artefato do GitHub Actions expira em 14/01/2027. A cópia entregue nesta conversa é o ZIP extraído desse artefato.

## Teste manual

- Em 2026-12-15, o usuário confirmou que o aplicativo Windows abriu corretamente.
- Esta confirmação valida o primeiro lançamento no ambiente do usuário.
- Ainda não equivale a uma validação visual de todas as telas, importação de LiveSet ou leitura completa de parâmetros.

## Limites mantidos

- Esta é uma prévia de desenvolvimento, não uma versão final.
- PR #1 permanece aberta e Draft; não foi mesclada.
- Nenhum preset foi alterado e nenhum comando foi enviado à BOSS GT-1.
- A aplicação continua sem escrita no hardware neste fluxo.

## Próxima validação manual

Após os ajustes automatizados seguintes, o próximo teste solicitado ao usuário será importar um arquivo LiveSet `.TSL` local e verificar se os patches e módulos reconhecidos aparecem na Studio View. A inspeção permanece somente leitura.
