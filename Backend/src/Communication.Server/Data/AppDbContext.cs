using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityUserContext<User>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>().Property(x => x.DisplayName).HasMaxLength(40).IsRequired();
        builder.Entity<User>().HasIndex(x => x.NormalizedEmail).IsUnique();
    }
}

