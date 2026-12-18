using Communication.Server.Features.Auth;
using Communication.Server.Features.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityUserContext<User>(options)
{
    public DbSet<RefreshSession> RefreshSessions => Set<RefreshSession>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<RefreshSession>().HasIndex(s => s.TokenHash).IsUnique();
        builder.Entity<RefreshSession>().HasOne<User>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<User>().Property(x => x.DisplayName).HasMaxLength(40).IsRequired();
        builder.Entity<User>().HasIndex(x => x.NormalizedEmail).IsUnique();
    }
}
