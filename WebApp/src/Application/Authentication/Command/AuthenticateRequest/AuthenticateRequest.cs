namespace WebApp.Application.Authentication.Command.AuthenticateRequest;
public class AuthenticateRequest
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
