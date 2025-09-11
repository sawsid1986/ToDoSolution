using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace WebApp.Application.Authentication.Command.AuthenticateRequest;
public class AuthneticateRequestCommand:IRequest<bool>
{
    public AuthenticateRequest AuthenticateRequest { get; init; } = new AuthenticateRequest();
}

public class AuthenticateRequestCommandHandler : IRequestHandler<AuthneticateRequestCommand, bool>
{
    private readonly IConfiguration _configuration;
    public AuthenticateRequestCommandHandler(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public Task<bool> Handle(AuthneticateRequestCommand request, CancellationToken cancellationToken)
    {
        // In a real application, you would validate the user's credentials here.
        // For simplicity, we'll skip that step and assume the credentials are valid.
        
        

        return Task.FromResult(request.AuthenticateRequest.UserName=="user99"&&request.AuthenticateRequest.Password=="Password1");
    }
}
