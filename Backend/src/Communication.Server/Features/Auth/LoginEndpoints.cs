using System.Security.Claims;
using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Identity;

namespace Communication.Server.Features.Auth;

public static class LoginEndpoints
{
    public static IEndpointRouteBuilder MapLoginEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/auth/login", async (LoginRequest request, LoginService service) =>
        {
            var response = await service.LoginAsync(request);
            return response is null ? Results.Problem(statusCode: 401, title: "E-mail ou senha inválidos") : Results.Ok(response);
        }).RequireRateLimiting("auth");
        endpoints.MapPost("/api/auth/refresh", async (RefreshRequest request, LoginService service) =>
        {
            var response = await service.RefreshAsync(request.RefreshToken);
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        }).RequireRateLimiting("auth");
        endpoints.MapPost("/api/auth/logout", async (RefreshRequest request, ClaimsPrincipal principal, LoginService service) =>
        {
            await service.LogoutAsync(principal.FindFirstValue(ClaimTypes.NameIdentifier)!, request.RefreshToken);
            return Results.NoContent();
        }).RequireAuthorization();
        endpoints.MapGet("/api/users/me", async (ClaimsPrincipal principal, UserManager<User> users) =>
        {
            var user = await users.GetUserAsync(principal);
            return user is null ? Results.Unauthorized() : Results.Ok(new RegisterResponse(user.Id, user.DisplayName, user.Email!, user.CreatedAt));
        }).RequireAuthorization();
        return endpoints;
    }
}
