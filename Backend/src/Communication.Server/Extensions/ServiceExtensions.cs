using Communication.Server.Data;
using Communication.Server.Features.Auth;
using Communication.Server.Features.Users;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddServerServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddProblemDetails();
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(configuration.GetConnectionString("Users") ?? "Data Source=astra.db"));
        services.AddIdentityCore<User>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 12;
            o.Password.RequireDigit = false;
            o.Password.RequireLowercase = false;
            o.Password.RequireUppercase = false;
            o.Password.RequireNonAlphanumeric = false;
        }).AddEntityFrameworkStores<AppDbContext>();
        services.AddScoped<AuthService>();
        return services;
    }
}
