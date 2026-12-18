using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Communication.Contracts.Requests;
using Communication.Contracts.Responses;
using Communication.Server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Communication.IntegrationTests;

public sealed class RoomTests
{
    [Fact]
    public async Task Creation_requires_authentication_and_leave_closes_room_without_deleting_user()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/rooms/", new { })).StatusCode);
        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Lucas", "room@example.com", "a long test password"));
        var login = (await (await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("room@example.com", "a long test password"))).Content.ReadFromJsonAsync<LoginResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        var response = await client.PostAsJsonAsync("/api/rooms/", new { });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var room = (await response.Content.ReadFromJsonAsync<RoomResponse>())!;
        Assert.Equal(8, room.Code.Length);
        Assert.Equal(login.User.Id, room.OwnerId);
        Assert.Equal(6, room.Capacity);
        Assert.Equal(login.User.Id, Assert.Single(room.Participants).UserId);
        var second = (await (await client.PostAsJsonAsync("/api/rooms/", new { })).Content.ReadFromJsonAsync<RoomResponse>())!;
        Assert.NotEqual(room.Code, second.Code);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/rooms/{room.Id}/members/me")).StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.NotNull((await db.Rooms.SingleAsync(r => r.Id == room.Id)).ClosedAt);
        Assert.False(await db.RoomMembers.AnyAsync(m => m.RoomId == room.Id));
        Assert.Equal(1, await db.Users.CountAsync());
    }

    [Fact]
    public async Task Non_member_cannot_close_another_users_room()
    {
        using var factory = new TestServer();
        using var client = factory.CreateClient();
        async Task<LoginResponse> Login(string email)
        {
            await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("User", email, "a long test password"));
            return (await (await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "a long test password"))).Content.ReadFromJsonAsync<LoginResponse>())!;
        }
        var owner = await Login("owner@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", owner.AccessToken);
        var room = (await (await client.PostAsJsonAsync("/api/rooms/", new { })).Content.ReadFromJsonAsync<RoomResponse>())!;
        var other = await Login("other@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", other.AccessToken);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"/api/rooms/{room.Id}/members/me")).StatusCode);
        using var scope = factory.Services.CreateScope();
        Assert.Null((await scope.ServiceProvider.GetRequiredService<AppDbContext>().Rooms.SingleAsync()).ClosedAt);
    }
}
