# Aplicação desktop

Base Avalonia, .NET 10 e CommunityToolkit.Mvvm. Views contêm a apresentação; ViewModels controlam estado e comandos; Services concentram navegação e acesso externo. Communication.Contracts é compartilhado com o backend.

```powershell
dotnet run --project Frontend/src/Communication.Desktop
```

O tema acompanha o sistema operacional. A tela inicial exibe os formulários Entrar e Criar conta em abas. Cadastro e login usam a API; as senhas são limpas ao alternar abas. Durante requisições, o formulário fica bloqueado para evitar envios repetidos. Erros são apresentados abaixo do formulário. Após cadastrar, entre com a conta criada. Após o login, a tela inicial mostra o nome e permite sair. Não exige que o backend esteja ligado para abrir.

A configuração é lida do diretório da aplicação: appsettings.json, appsettings.{ambiente}.json e variáveis ASTRA_, nessa ordem. Defina ASTRA_ENVIRONMENT=Development para usar o backend HTTP local na porta 5032. O padrão usa HTTPS local na porta 7219. Para outro servidor, defina ASTRA_Api__BaseUrl com a URL base, preferencialmente terminada em /. O timeout HTTP é de 15 segundos; tokens ficam somente em memória. Fechar o aplicativo exige novo login; armazenamento seguro e restauração automática de sessão ainda não foram implementados.

```powershell
$env:ASTRA_ENVIRONMENT = 'Development'
dotnet run --project Frontend/src/Communication.Desktop
```

O CI compila C# e AXAML em Release e verifica formatação e vulnerabilidades. Essa compilação não substitui testes visuais e de execução nos três sistemas operacionais.

Para usar os dois aplicativos, configure Auth__SigningKey no terminal do backend e execute `dotnet run --project Backend/src/Communication.Server --launch-profile http`. No terminal do desktop, use ASTRA_ENVIRONMENT=Development. Para acessar o banco migrado na raiz, configure ConnectionStrings__Users com o caminho absoluto de astra.db; caminhos relativos dependem do diretório de execução. Nunca desabilite a validação de certificados para usar HTTPS.

Os testes do desktop usam respostas HTTP simuladas para validar o cliente e os ViewModels, sem abrir uma janela. Execute `dotnet test Frontend/Communication.Desktop.slnx -c Release`. Eles complementam os testes HTTP reais do backend; ainda não são testes visuais de ponta a ponta.

Em Development, o aplicativo abre diretamente a tela principal com Perfil Dev, sem tokens e sem chamadas ao backend. Para testar cadastro e login, use outro ambiente (por exemplo ASTRA_ENVIRONMENT=Production) e configure ASTRA_Api__BaseUrl=http://localhost:5032/. Após o login real, a mesma tela principal usa os dados da conta. Os ícones do header abrem painéis iniciais de perfil, configurações e adicionar amigo, ainda sem funcionalidades de edição ou amizade.

Criar chamada usa a API quando houver login real. Em Development, continua abrindo a prévia sem autenticação. Para testar a sala real, use ASTRA_ENVIRONMENT=Production e ASTRA_Api__BaseUrl=http://localhost:5032/, faça login e crie uma chamada. Sair do proprietário encerra a sala no servidor; falhas de rede mantêm a tela aberta para tentar novamente.
