namespace Communication.Contracts.Responses;

public sealed record RegisterResponse(string Id, string DisplayName, string Email, DateTimeOffset CreatedAt);
