# GT-1 Tone Studio

Aplicativo Windows independente para edição local de patches do BOSS GT-1.

## Objetivos
- Editar e organizar patches localmente, sem depender de BOSS Tone Central ou login.
- Preservar os arquivos de preset originais: importação e leitura nunca modificam a origem.
- Oferecer Editor, Signal Chain e Studio View.
- Utilizar catálogo técnico rastreável à documentação oficial do GT-1.
- Separar a camada de comunicação com o equipamento da edição offline.

## Estado do projeto
A fundação de domínio e serviços locais está implementada, junto de uma primeira janela WPF para indexar, pesquisar, filtrar e selecionar presets locais. O codec GT-1, editor de parâmetros, Signal Chain, Studio View e comunicação com o equipamento ainda dependem de validação técnica.

## Requisito de desenvolvimento
- .NET 10 SDK (LTS).
- Windows com suporte a WPF.

## Executar a aplicação WPF (Windows)
Com o .NET 10 SDK instalado, abra um terminal na raiz do repositório e execute:

```powershell
dotnet run --project .\src\GT1.Editor.App\GT1.Editor.App.csproj
```

Na janela inicial, informe o caminho da pasta que contém os arquivos `.TSL` e clique em **Indexar pasta**. A indexação é recursiva e somente leitura; o índice auxiliar é salvo em `%LOCALAPPDATA%\GT1-Tone-Studio\Library\preset-library-index.json`. A primeira versão filtra a extensão `.TSL`; não renomeie os arquivos para fazê-los aparecer.

## Arquitetura planejada
- `src/GT1.Editor.App` — inicialização e composição WPF.
- `src/GT1.Editor.UI` — telas, componentes e temas.
- `src/GT1.Editor.Core` — modelos de domínio e regras.
- `src/GT1.Editor.Protocol` — transporte e protocolo do dispositivo.
- `src/GT1.Editor.Presets` — leitura, validação e gravação local de patches.
- `src/GT1.Editor.Effects` — catálogo de efeitos e parâmetros.
- `src/GT1.Editor.Infrastructure` — arquivos, configurações e logging.
- `data/catalog` — catálogo estruturado com proveniência.
- `docs` — decisões técnicas e especificações.

## Segurança de dados
1. Nunca editar um arquivo-fonte importado diretamente.
2. Manter o conteúdo desconhecido/desconhecido pelo parser durante round-trip.
3. Salvar alterações em novo arquivo ou cópia explícita.
4. Não transmitir comandos ao GT-1 durante os testes offline.
5. Não implementar escrita no hardware até existir especificação validada e autorização explícita.

## Documentação de referência
- BOSS GT-1 Parameter Guide / Sound List: `GT-1_parameter_e01.pdf`.
- BOSS GT-1 Owner's Manual: `GT-1_eng02_W.pdf`.
- BOSS Tone Studio for GT-1 manual: `BTS_GT-1_e01_W.pdf`.

Consulte `docs/ARCHITECTURE.md`, `docs/CATALOG_STATUS.md` e `data/catalog/gt1-catalog.v0.1.json`.
