# Aplicação desktop

Base Avalonia, .NET 10 e CommunityToolkit.Mvvm. Views contêm a apresentação; ViewModels controlam estado e comandos; Services concentram navegação e acesso externo. Communication.Contracts é compartilhado com o backend.

```powershell
dotnet run --project Frontend/src/Communication.Desktop
```

O tema acompanha o sistema operacional. A tela inicial exibe os formulários Entrar e Criar conta em abas. Os botões estão desabilitados até a integração com a API; as senhas são limpas ao alternar abas. Não exige que o backend esteja ligado para abrir.

A configuração é lida do diretório da aplicação: appsettings.json, appsettings.{ambiente}.json e variáveis ASTRA_, nessa ordem. Defina ASTRA_ENVIRONMENT=Development para usar o backend HTTP local na porta 5032. O padrão usa HTTPS local na porta 7219. Para outro servidor, defina ASTRA_Api__BaseUrl com a URL base, preferencialmente terminada em /. O timeout HTTP é de 15 segundos; não existe integração de autenticação nesta etapa.

```powershell
$env:ASTRA_ENVIRONMENT = 'Development'
dotnet run --project Frontend/src/Communication.Desktop
```

O CI compila C# e AXAML em Release e verifica formatação e vulnerabilidades. Essa compilação não substitui testes visuais e de execução nos três sistemas operacionais.
