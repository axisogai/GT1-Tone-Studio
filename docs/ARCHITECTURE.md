# Arquitetura — GT-1 Tone Studio

## 1. Direção técnica
Aplicativo desktop Windows em C#/.NET com WPF. A interface não deve conter lógica de codec, protocolo ou regras de catálogo.

## 2. Projetos e responsabilidades

| Projeto | Responsabilidade | Dependências permitidas |
|---|---|---|
| GT1.Editor.App | Bootstrap, DI, ciclo de vida | UI, Infrastructure |
| GT1.Editor.UI | Views, ViewModels, comandos | Core, Effects, Presets |
| GT1.Editor.Core | Entidades, value objects, interfaces | Nenhuma camada externa |
| GT1.Editor.Effects | Catálogo, metadados e validação de parâmetros | Core |
| GT1.Editor.Presets | Parser, serializer, import/export e validação | Core, Effects |
| GT1.Editor.Protocol | Transporte USB/MIDI e protocolo GT-1 | Core |
| GT1.Editor.Infrastructure | Persistência local, logging, settings | Core |

## 3. Domínio inicial

- Patch: identidade, nome, slot quando conhecido, metadados e sequência de registros.
- EffectBlock: posição lógica, categoria/bloco, tipo selecionado, estado e parâmetros.
- EffectDefinition: nome oficial, família, descrição e parâmetros suportados.
- ParameterDefinition: identificador, nome de exibição, tipo, unidade, limites e enumerações.
- ParameterValue: valor tipado sem perda da representação original.
- RawRecord: registro binário original, inclusive registros ainda não interpretados.
- PresetDocument: documento importado, diagnóstico do parser e estado de modificação.

## 4. Fluxos

### Importação
Arquivo -> cópia de trabalho em memória -> parser -> diagnóstico -> PatchDocument -> UI.

A importação é somente leitura. O arquivo original não será aberto para escrita.

### Edição
UI -> comando de domínio -> validação de parâmetro -> documento de trabalho marcado como alterado.

### Exportação local
Documento de trabalho -> serializer -> validação de round-trip -> novo arquivo de destino.

### Comunicação futura
UI -> serviço de aplicação -> interface IDeviceTransport -> implementação de transporte. A camada de UI não acessa portas diretamente.

## 5. Estratégia de preservação binária
- Preservar bytes e registros desconhecidos.
- Distinguir marcadores estruturais de parâmetros.
- Não inferir tipo ou escala de um campo sem evidência.
- Registrar offsets, comprimentos e bytes originais.
- Round-trip sem edição deve produzir bytes idênticos.
- Edição de campo conhecido deve alterar apenas o payload autorizado e manter o restante idêntico.

## 6. Signal Chain e Studio View
A Signal Chain será uma representação semântica da ordem dos blocos e seus estados. A Studio View será uma apresentação alternativa do mesmo modelo, nunca uma segunda fonte de dados.

Os vetores fornecidos pelo usuário serão tratados como assets externos versionados. O catálogo visual deve guardar referência ao asset, fabricante/modelo, vista, dimensões e licença/proveniência quando aplicável. Não substituir assets reais por imagens genéricas sem autorização.

## 7. Contrato visual da Studio View

A Studio View e a Signal Chain são projeções do mesmo PatchDocument e compartilham seleção e comandos de edição. Assets são metadados de apresentação, não identidade de efeito nem estado do domínio. Associações exatas exigem evidência e aprovação; imagens ilustrativas devem ser rotuladas como tal. Consulte `docs/STUDIO_VIEW_VISUAL_CONTRACT.md`.

## 8. Limites de segurança
- Modo offline como padrão.
- Nenhuma escrita no GT-1 durante desenvolvimento e testes atuais.
- Testes com arquivos de preset locais.
- Operações de hardware isoladas e desabilitadas até validação do protocolo.
- Nunca sobrescrever silenciosamente presets de origem.
