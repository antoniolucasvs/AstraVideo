# Backend

Executar com .NET 10. Configure `Auth__SigningKey` no ambiente com uma chave aleatória de pelo menos 32 bytes. Nunca salve a chave no repositório. Uma chave estável é necessária para validar tokens após reiniciar o servidor.

```powershell
dotnet run --project Backend/src/Communication.Server
```

O SQLite usa `ConnectionStrings__Users` (padrão: `Data Source=astra.db`, relativo ao diretório de execução). As migrations são aplicadas ao iniciar.

Bancos antigos criados por EnsureCreated não possuem histórico de migrations e não podem receber automaticamente a migration inicial. Eles não são apagados ou alterados por esta implementação. Para testar com um banco novo sem perder dados, configure outro arquivo, por exemplo `ConnectionStrings__Users=Data Source=astra-auth.db`. Antes de migrar um banco antigo, faça backup consistente e planeje a importação dos usuários; não marque a migration inicial como aplicada sem criar também a tabela de sessões.

## Autenticação

- POST /api/auth/login: email e password; retorna usuário, accessToken, expiresAt e refreshToken.
- POST /api/auth/refresh: refreshToken; substitui o token de renovação, invalidando o anterior.
- POST /api/auth/logout: refreshToken, com Authorization: Bearer; revoga somente a sessão pertencente ao usuário autenticado.
- GET /api/users/me: Authorization: Bearer; consulta usuário atual.

JWT dura 15 minutos; renovação dura 30 dias. Logout não invalida JWT já emitido. Após cinco senhas incorretas, a conta fica bloqueada por cinco minutos. Login e renovação compartilham limite de 20 requisições por minuto por IP, em memória e por instância. Em proxy reverso, configure proxies confiáveis antes de depender do IP encaminhado. Publique com HTTPS.

No desktop, guarde tokens no armazenamento seguro do sistema operacional. Reutilizar token de renovação antigo retorna 401; ainda não há revogação de toda a família por detecção de reutilização.

```powershell
dotnet test Backend/Communication.slnx -c Release
```

Para gerar migrations: restaure a ferramenta com `dotnet tool restore`, configure a chave e execute `dotnet ef migrations add Nome --project Backend/src/Communication.Server --output-dir Data/Migrations`.

## Salas
POST /api/rooms/ cria uma sala autenticada com código aleatório de 8 caracteres e o proprietário como primeiro membro. DELETE /api/rooms/{roomId}/members/me remove o membro autenticado; nesta etapa, a saída do proprietário encerra a sala. Entrada por código e presença ainda não estão implementadas. A migration AddRooms será aplicada no próximo início do backend; reinicie o processo para carregar os novos endpoints.
