# Auditoria local dos assets visuais

O script \`Inspect-VisualAssets.ps1\` faz uma leitura técnica dos PNGs listados em \`data/assets/asset-manifest.v1.json\`. Ele não edita, renomeia, converte nem move arquivos originais.

## Dados coletados

- existência e unicidade do nome do arquivo no diretório informado;
- tamanho em bytes e SHA-256;
- largura, altura, proporção e formato de pixels;
- presença de canal alpha e de pixels parcialmente/totalmente transparentes;
- retângulo delimitador dos pixels visíveis (alpha maior que zero);
- margens transparentes em pixels nos quatro lados;
- erros de leitura, arquivos ausentes e nomes duplicados.

O relatório não tenta inferir perspectiva, orientação, semelhança com equipamento real ou correspondência com efeitos da GT-1. Esses itens exigem inspeção visual e validação separada.

## Execução no Windows

1. Sincronize a pasta Dropbox \`GT1\` no computador e confirme que os PNGs estão disponíveis localmente.
2. Abra o PowerShell na pasta raiz do clone de \`GT1-Tone-Studio\`.
3. Execute (ajuste somente o caminho da pasta Dropbox, se necessário):

\`\`\`powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\tools\AssetAudit\Inspect-VisualAssets.ps1 -AssetRoot "$env:USERPROFILE\Dropbox\GT1" -OutputDirectory ".\artifacts\visual-audit"
\`\`\`

Se a pasta Dropbox estiver em outro local, substitua o valor de \`-AssetRoot\` pelo caminho local completo da pasta \`GT1\`. Não use o link web do Dropbox: o parâmetro precisa apontar para uma pasta local sincronizada.

## Saídas

- \`artifacts\visual-audit\visual-asset-audit.csv\` — planilha para filtrar e revisar.
- \`artifacts\visual-audit\visual-asset-audit.json\` — relatório estruturado para futura atualização controlada do manifesto.

O script usa o manifesto como referência e procura os arquivos pelo nome em toda a árvore de \`AssetRoot\`. Se encontrar o mesmo nome mais de uma vez, marca o item como ambíguo em vez de escolher arbitrariamente.

## Limites e segurança

- Compatível com Windows PowerShell 5.1 e .NET Framework com \`System.Drawing\`.
- Processamento local; não envia imagens para serviços externos.
- Somente leitura sobre a pasta de origem.
- Não atualiza automaticamente o manifesto. Os resultados devem ser revisados antes de qualquer alteração versionada.
- A caixa delimitadora é calculada pela opacidade (\`A > 0\`); sombras ou pixels semitransparentes também contam como conteúdo.
