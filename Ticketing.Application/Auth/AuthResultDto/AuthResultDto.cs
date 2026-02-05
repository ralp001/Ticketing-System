namespace Ticketing.Application.Auth;

public sealed class AuthResultDto
{
    public string AccessToken { get; init; } = default!;
    public string Role { get; init; } = default!;
}
