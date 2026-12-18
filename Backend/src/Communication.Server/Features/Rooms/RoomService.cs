using System.Security.Cryptography;
using Communication.Contracts.Responses;
using Communication.Server.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Communication.Server.Features.Rooms;

public sealed class RoomService(AppDbContext db)
{
    public async Task<RoomResponse?> CreateAsync(string userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null) return null;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var room = new Room { OwnerId = userId, Code = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 8) };
            db.Rooms.Add(room);
            db.RoomMembers.Add(new RoomMember { RoomId = room.Id, UserId = userId });
            try
            {
                await db.SaveChangesAsync();
                return new(room.Id, room.Code, userId, 6, [new(userId, user.DisplayName)]);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
            {
                db.ChangeTracker.Clear();
            }
        }
        throw new InvalidOperationException("Não foi possível gerar um código único.");
    }

    public async Task<bool> LeaveAsync(string roomId, string userId)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var member = await db.RoomMembers.SingleOrDefaultAsync(m => m.RoomId == roomId && m.UserId == userId);
        if (member is null) return false;
        var room = await db.Rooms.SingleAsync(r => r.Id == roomId);
        // Nesta etapa só existe o criador: sair encerra a sala e invalida seu código.
        if (room.OwnerId == userId)
        {
            room.ClosedAt = DateTime.UtcNow;
            await db.RoomMembers.Where(m => m.RoomId == roomId).ExecuteDeleteAsync();
        }
        else db.RoomMembers.Remove(member);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }
}
