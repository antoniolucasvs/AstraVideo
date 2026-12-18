using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Features.Auth;

public sealed record RegistrationResult(RegisterResponse? User, Dictionary<string, string[]> Errors);

public sealed class AuthService(UserManager<User> users)
{
    public async Task<RegistrationResult> RegisterAsync(RegisterRequest request)
    {
        var errors = AuthValidator.Validate(request);
        if (errors.Count > 0) return new(null, errors);
        var user = new User
        {
            DisplayName = request.DisplayName!.Trim(),
            Email = request.Email!.Trim(),
            UserName = Guid.NewGuid().ToString("N")
        };
        IdentityResult result;
        try
        {
            result = await users.CreateAsync(user, request.Password!);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return new(null, new() { ["email"] = ["Este e-mail já está cadastrado."] });
        }
        if (!result.Succeeded)
            return new(null, result.Errors.GroupBy(e => e.Code.Contains("Password") ? "password" : "email")
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));
        return new(new(user.Id, user.DisplayName, user.Email!, user.CreatedAt), new());
    }
}
