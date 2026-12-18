using System.Net;
using System.Net.Http.Json;
using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Data;
using Communication.Server.Features.Auth;
using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Communication.IntegrationTests;

public sealed class RegistrationTests
{
    private const string Password = "uma senha longa para teste";

    [Fact]
    public async Task Valid_registration_persists_user_with_verifiable_hash_and_safe_response()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(" Lucas ", " lucas@example.com ", Password));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(user);
        Assert.Equal("Lucas", user.DisplayName);
        Assert.Equal("lucas@example.com", user.Email);
        var json = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("securityStamp", json, StringComparison.OrdinalIgnoreCase);
        using var scope = factory.Services.CreateScope();
        var stored = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.SingleAsync();
        Assert.Equal(user.Id, stored.Id);
        Assert.NotEqual(Password, stored.PasswordHash);
        Assert.True(await scope.ServiceProvider.GetRequiredService<UserManager<User>>().CheckPasswordAsync(stored, Password));
    }

    [Fact]
    public async Task Duplicate_email_is_rejected_ignoring_case_and_spaces()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Lucas", "lucas@example.com", Password))).StatusCode);
        var duplicate = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Outro", " LUCAS@EXAMPLE.COM ", Password));
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        using var scope = factory.Services.CreateScope();
        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.CountAsync());
    }

    [Fact]
    public async Task Invalid_request_returns_field_errors_without_persisting_user()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("A", "invalid", "short"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("displayName", json);
        Assert.Contains("email", json);
        Assert.Contains("password", json);
        using var scope = factory.Services.CreateScope();
        Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.CountAsync());
    }

    [Theory]
    [InlineData(2, 12, true)]
    [InlineData(40, 128, true)]
    [InlineData(1, 12, false)]
    [InlineData(41, 12, false)]
    [InlineData(2, 11, false)]
    [InlineData(2, 129, false)]
    public void Validator_enforces_length_boundaries(int nameLength, int passwordLength, bool valid)
    {
        var errors = AuthValidator.Validate(new RegisterRequest(new string('a', nameLength), "test@example.com", new string('p', passwordLength)));
        Assert.Equal(valid, errors.Count == 0);
    }

    [Fact]
    public void Validator_rejects_missing_fields()
    {
        Assert.Equal(3, AuthValidator.Validate(new RegisterRequest(null, null, null)).Count);
    }
}

internal sealed class TestServer : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public TestServer() => connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Auth:SigningKey", Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48)));
        builder.ConfigureServices(services =>
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) connection.Dispose();
    }
}
