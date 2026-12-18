using Communication.Server.Features.Auth;

namespace Communication.Server.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapServerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapAuthEndpoints();
        endpoints.MapLoginEndpoints();
        return endpoints;
    }
}
