using Communication.Server.Features.Rooms;
using Communication.Server.Features.Auth;

namespace Communication.Server.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapServerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapRoomEndpoints();
        endpoints.MapAuthEndpoints();
        endpoints.MapLoginEndpoints();
        return endpoints;
    }
}

