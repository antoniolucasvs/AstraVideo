using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Communication.IntegrationTests;

public sealed class LoginTests
{
    private const string Password = "uma senha longa para teste";

    [Fact]
    public async Task Expired_access_token_and_excessive_attempts_are_rejected()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        var configuration = factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
        var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
            "Communication.Server", "Communication.Desktop",
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration["Auth:SigningKey"]!)),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/users/me")).StatusCode);
        for (var i = 0; i < 20; i++)
            await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(null, null));
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(null, null))).StatusCode);
    }
    [Fact]
    public async Task Login_refresh_logout_and_protected_profile_work()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/users/me")).StatusCode);
        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Lucas", "lucas@example.com", Password));
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(" LUCAS@example.com ", Password));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        Assert.True(login.ExpiresAt > DateTimeOffset.UtcNow);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/users/me")).StatusCode);
        using (var scope = factory.Services.CreateScope())
        {
            var session = await scope.ServiceProvider.GetRequiredService<AppDbContext>().RefreshSessions.SingleAsync();
            Assert.NotEqual(login.RefreshToken, session.TokenHash);
        }
        var renewed = await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(login.RefreshToken));
        Assert.Equal(HttpStatusCode.OK, renewed.StatusCode);
        var next = (await renewed.Content.ReadFromJsonAsync<LoginResponse>())!;
        Assert.NotEqual(login.RefreshToken, next.RefreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(login.RefreshToken))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync("/api/auth/logout", new RefreshRequest(next.RefreshToken))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(next.RefreshToken))).StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_have_same_response_and_account_locks()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Lucas", "lucas@example.com", Password));
        var unknown = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("unknown@example.com", Password));
        for (var i = 0; i < 5; i++)
        {
            var wrong = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("lucas@example.com", "incorrect password"));
            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
            Assert.Equal(unknown.StatusCode, wrong.StatusCode);
        }
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("lucas@example.com", Password))).StatusCode);
    }

    [Fact]
    public async Task Expired_refresh_token_is_rejected()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Lucas", "lucas@example.com", Password));
        var login = (await (await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("lucas@example.com", Password))).Content.ReadFromJsonAsync<LoginResponse>())!;
        using (var scope = factory.Services.CreateScope())
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().RefreshSessions.ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiresAt, DateTime.UtcNow.AddDays(-1)));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(login.RefreshToken))).StatusCode);
    }
}

