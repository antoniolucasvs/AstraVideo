using Microsoft.AspNetCore.Identity;

namespace Communication.Server.Features.Users;

public sealed class User : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

