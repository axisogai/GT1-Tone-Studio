# Formato de preset — investigação controlada

## Estado
Formato binário ainda não especificado neste repositório. Nenhuma estrutura, offset, checksum ou regra de serialização será presumida.

## Evidência necessária
Para cada amostra local, registrar:
- nome do arquivo e tamanho;
- SHA-256;
- origem e método de obtenção;
- se é patch individual, backup, exportação ou outro contêiner;
- bytes/offsets efetivamente observados;
- resultado do parser e bytes não interpretados.

## Regras do parser
1. Leitura em modo somente leitura.
2. Validar limites antes de cada leitura e evitar overflow de offsets/comprimentos.
3. Não descartar bytes desconhecidos.
4. Não classificar marcadores estruturais como parâmetros.
5. Reportar explicitamente parsing incompleto e motivo.
6. Manter o buffer original imutável.
7. Para arquivo válido, serialização sem alterações deve resultar em igualdade byte a byte.

## Regras do serializer
- Nunca sobrescrever a amostra de origem.
- Escrever em novo destino, inicialmente desabilitado até a implementação do formato estar validada.
- Alterar apenas campos conhecidos e tipados.
- Recalcular checksums/comprimentos somente quando a regra estiver comprovada.
- Reabrir o arquivo gerado e comparar estrutura, valores e bytes preservados.

## Plano de validação
- Corpus com amostras distintas e hashes fixos.
- Testes de truncamento em cada fronteira de registro.
- Comprimentos inválidos e valores fora dos limites.
- Registros desconhecidos no início, meio e fim.
- Round-trip sem edição.
- Edição de um único parâmetro e auditoria do diff binário.
- Garantir que a amostra original permaneça idêntica.

## Segurança
Os primeiros marcos implementam apenas leitura, inspeção e testes offline. Comunicação e escrita no hardware ficam fora do escopo até uma especificação independente, revisão e autorização explícita.
