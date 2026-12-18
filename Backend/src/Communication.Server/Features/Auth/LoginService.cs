using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Data;
using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Features.Auth;

public sealed class LoginService(UserManager<User> users, AppDbContext db, TokenService tokens)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 254 || request.Password is null || request.Password.Length is < 1 or > 128) return null;
        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null || await users.IsLockedOutAsync(user)) return null;
        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user);
            return null;
        }
        await users.ResetAccessFailedCountAsync(user);
        return await CreateSessionAsync(user);
    }

    public async Task<LoginResponse?> RefreshAsync(string? token)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 256) return null;
        var hash = TokenService.Hash(token);
        await using var transaction = await db.Database.BeginTransactionAsync();
        var session = await db.RefreshSessions.SingleOrDefaultAsync(s => s.TokenHash == hash);
        if (session is null || session.Revoked || session.ExpiresAt <= DateTime.UtcNow) return null;
        var user = await users.FindByIdAsync(session.UserId);
        if (user is null || await users.IsLockedOutAsync(user)) return null;
        var changed = await db.RefreshSessions.Where(s => s.Id == session.Id && !s.Revoked)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.Revoked, true));
        if (changed != 1) return null;
        var response = await CreateSessionAsync(user);
        await transaction.CommitAsync();
        return response;
    }

    public async Task LogoutAsync(string userId, string? token)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 256) return;
        var hash = TokenService.Hash(token);
        await db.RefreshSessions.Where(s => s.UserId == userId && s.TokenHash == hash && !s.Revoked)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.Revoked, true));
    }

    private async Task<LoginResponse> CreateSessionAsync(User user)
    {
        var refresh = TokenService.NewRefreshToken();
        db.RefreshSessions.Add(new RefreshSession { UserId = user.Id, TokenHash = TokenService.Hash(refresh), ExpiresAt = DateTime.UtcNow.AddDays(30) });
        await db.SaveChangesAsync();
        var access = tokens.CreateAccessToken(user);
        return new(new(user.Id, user.DisplayName, user.Email!, user.CreatedAt), access.Token, access.ExpiresAt, refresh);
    }
}
