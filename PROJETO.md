# Aplicativo desktop de voz, vídeo e compartilhamento de tela

## Visão geral

O projeto é uma alternativa simplificada ao Discord para grupos de duas a seis pessoas. A ideia é permitir que amigos conversem, troquem mensagens e compartilhem a tela enquanto jogam, estudam ou trabalham, com baixo consumo de CPU, memória e rede.

O aplicativo será desenvolvido para Windows, Linux e macOS, com preferência por C# e pelo ecossistema .NET.

## Como funciona uma sala

Uma pessoa cria uma sala privada e compartilha o código de convite com o grupo. Quem entra pode ver os participantes, conversar pelo chat de texto e participar da chamada de voz. Cada pessoa controla o próprio microfone e pode ligar a câmera, que começa desligada.

Uma pessoa por vez pode compartilhar a tela. Os demais escolhem se querem assistir e podem interromper a visualização sem sair da chamada. Por exemplo, em uma sala com seis pessoas, se apenas duas quiserem acompanhar uma demonstração, somente elas receberão o vídeo da tela.

## Arquitetura proposta

| Componente | Tecnologia | Função |
|---|---|---|
| Aplicativo desktop | Avalonia UI, C#, AXAML e MVVM | Interface e integração com câmera, microfone e captura de tela |
| Backend | ASP.NET Core Minimal APIs em .NET 10 | Autenticação, salas, convites e permissões |
| Comunicação em tempo real | SignalR | Chat, presença e troca de informações para estabelecer as chamadas |
| Banco de dados | SQLite com Entity Framework Core | Usuários, salas, convites e histórico de mensagens |
| Voz, vídeo e tela | WebRTC ponto a ponto (P2P) | Transmissão de mídia entre os participantes |
| Conectividade | STUN e TURN com Coturn | Apoio à conexão direta e retransmissão quando ela for inviável |

O backend será um monólito modular, com os recursos de gerenciamento reunidos em uma única aplicação. O servidor organiza as salas e ajuda os participantes a estabelecer as conexões. Quando a conexão direta é possível, o áudio e o vídeo circulam entre os computadores dos participantes. Se a rede impedir esse caminho, o TURN retransmite a mídia, o que aumenta o tráfego do servidor.

## Desempenho e limites

A prioridade é manter a chamada de voz estável enquanto outros programas usam o computador. O perfil inicial de compartilhamento é de 720p a 30 quadros por segundo, com possibilidade de reduzir a taxa de quadros para conteúdo estático, como código e documentos. A captura pode ser suspensa quando ninguém estiver assistindo.

O principal limite do P2P é o upload de quem compartilha a tela. Uma transmissão de 2 Mbps para cinco espectadores exige cerca de 10 Mbps de upload do apresentador, além do áudio e do tráfego dos protocolos. Esse custo ajuda a explicar o limite inicial de seis participantes e a opção de assistir sob demanda.

A biblioteca WebRTC para .NET ainda está em aberto. A escolha depende da compatibilidade com os três sistemas operacionais e do consumo de recursos durante chamadas reais.


Backend/
├── src/
│   ├── Communication.Server/
│   │   ├── Features/
│   │   │   ├── Auth/
│   │   │   │   ├── AuthEndpoints.cs
│   │   │   │   ├── AuthService.cs
│   │   │   │   ├── TokenService.cs
│   │   │   │   └── AuthValidator.cs
│   │   │   │
│   │   │   ├── Users/
│   │   │   │   ├── User.cs
│   │   │   │   ├── UserEndpoints.cs
│   │   │   │   └── UserService.cs
│   │   │   │
│   │   │   ├── Rooms/
│   │   │   │   ├── Room.cs
│   │   │   │   ├── RoomMember.cs
│   │   │   │   ├── RoomEndpoints.cs
│   │   │   │   └── RoomService.cs
│   │   │   │
│   │   │   ├── Invites/
│   │   │   │   ├── Invite.cs
│   │   │   │   ├── InviteEndpoints.cs
│   │   │   │   └── InviteService.cs
│   │   │   │
│   │   │   ├── Messages/
│   │   │   │   ├── Message.cs
│   │   │   │   ├── MessageEndpoints.cs
│   │   │   │   └── MessageService.cs
│   │   │   │
│   │   │   ├── Calls/
│   │   │   │   ├── CallSession.cs
│   │   │   │   ├── CallService.cs
│   │   │   │   └── ScreenShareService.cs
│   │   │   │
│   │   │   └── Presence/
│   │   │       ├── PresenceService.cs
│   │   │       └── ConnectionManager.cs
│   │   │
│   │   ├── Hubs/
│   │   │   ├── CommunicationHub.cs
│   │   │   └── SignalingHub.cs
│   │   │
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Configurations/
│   │   │   └── Migrations/
│   │   │
│   │   ├── Middleware/
│   │   │   └── ExceptionMiddleware.cs
│   │   │
│   │   ├── Extensions/
│   │   │   ├── ServiceExtensions.cs
│   │   │   └── EndpointExtensions.cs
│   │   │
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Program.cs
│   │   ├── Dockerfile
│   │   └── Communication.Server.csproj
│   │
│   └── Communication.Contracts/
│       ├── Requests/
│       ├── Responses/
│       ├── Events/
│       ├── Enums/
│       └── Communication.Contracts.csproj
│
├── tests/
│   ├── Communication.UnitTests/
│   └── Communication.IntegrationTests/
│
├── docker-compose.yml
├── .gitignore
└── Communication.slnx