# Fronteira de comunicação com o BOSS GT-1

## Estado atual
Nenhum transporte ou protocolo do GT-1 foi implementado. A primeira versão do aplicativo deve funcionar sem equipamento conectado.

## Interface futura
A camada de protocolo deverá expor uma abstração de transporte e operações explicitamente tipadas. UI e domínio não devem abrir portas USB/MIDI diretamente.

## Fases permitidas para investigação
1. Detecção passiva de dispositivo e capacidades.
2. Consulta de identidade/estado somente quando documentada e autorizada.
3. Captura de tráfego de leitura em ambiente controlado.
4. Implementação de decodificação e testes com capturas offline.

## Operações bloqueadas neste estágio
- Envio de preset ao equipamento.
- Alteração de memória/patch no equipamento.
- Factory reset, bulk write ou qualquer comando de gravação.
- Testes de escrita em hardware real.

## Requisitos de implementação futura
- Logs de bytes transmitidos/recebidos com timestamp.
- Timeouts, cancelamento e recuperação de desconexão.
- Validação de tamanho e integridade antes de decodificar.
- Separação clara entre operações de leitura e escrita.
- Escrita desabilitada por padrão e protegida por confirmação explícita em etapa futura.
