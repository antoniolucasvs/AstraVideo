namespace Communication.Contracts.Responses;

public sealed record RoomParticipantResponse(string UserId, string DisplayName);
public sealed record RoomResponse(string Id, string Code, string OwnerId, int Capacity, IReadOnlyList<RoomParticipantResponse> Participants);
