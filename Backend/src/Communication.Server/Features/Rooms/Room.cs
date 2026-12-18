namespace Communication.Server.Features.Rooms;

public sealed class Room
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Code { get; set; } = "";
    public string OwnerId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
}
public sealed class RoomMember
{
    public string RoomId { get; set; } = "";
    public string UserId { get; set; } = "";
}
