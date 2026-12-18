using Communication.Contracts.Requests;

namespace Communication.Server.Features.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/auth/register", async (RegisterRequest request, AuthService service) =>
        {
            var result = await service.RegisterAsync(request);
            return result.User is null
                ? Results.ValidationProblem(result.Errors)
                : Results.Json(result.User, statusCode: 201);
        });
        return endpoints;
    }
}
