namespace Communication.Contracts.Responses;

public sealed record LoginResponse(RegisterResponse User, string AccessToken, DateTimeOffset ExpiresAt, string RefreshToken);
