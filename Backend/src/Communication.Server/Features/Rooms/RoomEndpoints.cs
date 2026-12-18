using System.Security.Claims;
namespace Communication.Server.Features.Rooms;

public static class RoomEndpoints
{
    public static IEndpointRouteBuilder MapRoomEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/rooms").RequireAuthorization();
        group.MapPost("/", async (ClaimsPrincipal principal, RoomService service) =>
        {
            var room = await service.CreateAsync(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return room is null ? Results.Unauthorized() : Results.Json(room, statusCode: 201);
        }).RequireRateLimiting("auth");
        group.MapDelete("/{roomId}/members/me", async (string roomId, ClaimsPrincipal principal, RoomService service) =>
            await service.LeaveAsync(roomId, principal.FindFirstValue(ClaimTypes.NameIdentifier)!)
                ? Results.NoContent() : Results.NotFound());
        return endpoints;
    }
}
