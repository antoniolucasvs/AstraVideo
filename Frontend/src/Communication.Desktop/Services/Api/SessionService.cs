using System;
using System.Threading.Tasks;
using Communication.Contracts.Responses;

namespace Communication.Desktop.Services.Api;

// Tokens permanecem somente em memória; fechar o aplicativo exige novo login.
public sealed class SessionService(ApiClient api)
{
    public LoginResponse? Current { get; private set; }
    public void Start(LoginResponse session) => Current = session;
    public async Task LogoutAsync()
    {
        if (Current is null) return;
        if (Current.ExpiresAt <= DateTimeOffset.UtcNow)
            Current = await api.RefreshAsync(Current.RefreshToken);
        await api.LogoutAsync(Current);
        Current = null;
    }
}
