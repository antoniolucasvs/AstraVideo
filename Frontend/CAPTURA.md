# Captura local: prova técnica

A captura fica separada do aplicativo e do backend:

- Communication.Capture (net10.0): IScreenCaptureService, fonte selecionada e quadros BGRA8. Sem tipos Avalonia ou WinRT.
- Communication.Capture.Windows (net10.0-windows10.0.19041.0): Windows Graphics Capture, seletor nativo e dispositivo Direct3D11.
- Communication.Capture.Probe: diagnóstico de suporte do sistema e criação/liberação do dispositivo gráfico, sem capturar pixels.

O projeto Windows usa EnableWindowsTargeting para também ser compilado no CI Linux. O desktop continua com net10.0 e referencia apenas o contrato. A composição do serviço Windows com o host Avalonia será feita na etapa da prévia, com um target Windows para esse host; não há referência de uma aplicação neutra à biblioteca Windows.

## Diagnóstico

```powershell
dotnet run --project Frontend/tools/Communication.Capture.Probe -c Release
```

Nesta máquina, o diagnóstico confirmou Windows Graphics Capture e criação do dispositivo Direct3D11. Dentro do sandbox, a consulta WinRT retornou COMException 0x80070424; no processo normal do usuário, passou. O diagnóstico não abre seletor nem captura conteúdo.

## Contrato de consumo

Crie uma instância de WindowsScreenCaptureService por captura. Na thread de UI, chame SelectAndStartAsync com o HWND válido da janela Avalonia. O próprio serviço inicializa o GraphicsCapturePicker com esse handle. Cancelar retorna false, sem iniciar captura. Não reutilize o serviço simultaneamente para duas seleções.

Depois de retornar true, consuma ReadFramesAsync com um único consumidor e um CancellationToken. A captura usa CreateFreeThreaded, sem depender do dispatcher Avalonia; o consumidor precisará encaminhar a atualização da prévia à thread de UI. O canal retém no máximo um quadro, descartando o mais antigo quando o consumidor estiver atrasado. Cada quadro possui seu próprio byte[], em BGRA8, com stride Width * 4. Não há Bitmap de Avalonia nem superfície nativa exposta.

StopAsync interrompe a captura, completa o fluxo e libera frame pool, sessão e dispositivo. DisposeAsync também libera esses recursos. Cancelar a leitura não interrompe automaticamente a captura: use StopAsync ou await using. Fechar a fonte encerra a captura; falhas de leitura completam o fluxo com erro e tentam liberar os recursos. A aplicação futura deverá parar/dispor o serviço ao sair da sala e ao encerrar.

## Limites desta entrega

O backend, RoomView e botão de compartilhar não foram alterados. Nenhum áudio é capturado. A implementação faz cópia GPU → CPU na resolução nativa; ainda não redimensiona para 720p nem limita a 30 FPS. O canal evita acúmulo, mas não elimina o custo de copiar quadros que serão descartados. HDR, fontes protegidas e perda do dispositivo ainda precisam de validação específica. Não há fallback automático para GPU indisponível.

Ainda é necessário testar interativamente a seleção/cancelamento, a entrega de pixels, redimensionamento da fonte, fechamento, parada e reinício com o HWND Avalonia. CPU e memória não foram medidas. Compilação e diagnóstico de dispositivo não comprovam a captura visual completa.

Referências primárias: [Screen capture](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture), [CreateFreeThreaded](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.capture.direct3d11captureframepool.createfreethreaded).
