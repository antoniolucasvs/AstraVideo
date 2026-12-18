# Captura local de tela

O botão de compartilhar na sala abre o seletor nativo do Windows. Selecione uma tela ou janela para visualizar a captura local; clique novamente para parar. A seleção pode ser cancelada sem iniciar captura. Os participantes ficam em uma faixa compacta durante a prévia. Nada é transmitido pela rede e não há áudio de sistema.

```powershell
$env:ASTRA_ENVIRONMENT = 'Development'
dotnet run --project Frontend/src/Communication.Desktop
```

Crie uma chamada de demonstração e clique no ícone de compartilhar tela. A prévia também está disponível nas salas reais. Pare antes de selecionar uma fonte diferente. O aplicativo interrompe a captura ao sair da sala ou fechar a janela; fechar a fonte interrompe o fluxo e apresenta uma mensagem. Em Linux e macOS, o botão informa que a captura ainda não está disponível.

## Organização

- Communication.Capture: contrato independente da UI, quadros BGRA8 e redimensionamento.
- Communication.Capture.Windows: seletor Windows Graphics Capture e dispositivo Direct3D11; sem dependência de Avalonia ou backend.
- ScreenPreview: ciclo da prévia, cancelamento, estado e atualização de um WriteableBitmap na thread de UI.
- RoomView: fornece o HWND da janela, apresenta a imagem e invalida sua renderização a cada atualização.

No Windows, o desktop e os testes usam net10.0-windows10.0.19041.0 e referenciam o serviço Windows. Em outros sistemas, usam net10.0 e o serviço sem suporte. A solução compila a biblioteca Windows em Linux com EnableWindowsTargeting, mas não a executa. O CI valida o desktop nos runners Windows e Linux.

A captura usa CreateFreeThreaded e um canal limitado a um quadro, descartando quadros antigos quando necessário. Os quadros têm dados BGRA8 próprios e stride Width * 4. A cópia GPU → CPU é limitada a no máximo 30 vezes por segundo, e a saída é reduzida para caber em 1280 × 720 sem ampliar fontes menores. O redimensionamento inicial usa vizinho mais próximo. A superfície nativa ainda é copiada em sua resolução original antes da redução; otimizações na GPU e qualidade de filtragem ficam para depois.

ReadFramesAsync admite um único consumidor. Cancelar a leitura não para a captura: StopAsync ou DisposeAsync são necessários. O controlador cancela e aguarda o consumidor antes de liberar a imagem. O HWND deve pertencer à janela da aplicação, e a seleção precisa ser iniciada na thread de UI.

## Validação e limites

O diagnóstico já confirmou suporte de Windows Graphics Capture e criação/liberação do dispositivo Direct3D11 nesta máquina, fora do sandbox. Dentro do sandbox a consulta WinRT retorna COMException 0x80070424. O diagnóstico não captura pixels:

```powershell
dotnet run --project Frontend/tools/Communication.Capture.Probe -c Release
```

Os testes automatizados verificam cancelamento, falta de suporte e dimensões de saída. A seleção interativa e a qualidade da prévia precisam ser conferidas manualmente: selecionar tela e janela, cancelar, parar/reiniciar, redimensionar/fechar a fonte, sair da sala e fechar o aplicativo. Testar também na altura mínima da janela. Não houve medição de CPU e memória nem validação visual de captura nesta sessão. O limite de 30 FPS é um teto; não é garantia de taxa sustentada.

Conteúdo protegido pode ficar preto. HDR e perda do dispositivo ainda precisam de testes específicos. Não há fallback de renderização para GPU indisponível, áudio, WebRTC ou transmissão remota.

Referências: [Screen capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture), [CreateFreeThreaded](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.capture.direct3d11captureframepool.createfreethreaded).
