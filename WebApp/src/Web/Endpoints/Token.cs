using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApp.Application.Authentication.Command.AuthenticateRequest;

namespace WebApp.Web.Endpoints;

public class Token : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(Authenticate);
    }

    public async Task<Results<Ok<string>, BadRequest>> Authenticate(ISender sender, JwtHelper jwtHelper,
        [FromBody] AuthenticateRequest authenticateRequest)
    {
        var reult = await sender.Send(new AuthneticateRequestCommand() { AuthenticateRequest = authenticateRequest });
        if (!reult)
        {
            return TypedResults.BadRequest();
        }

        return TypedResults.Ok(jwtHelper.GenerateJwtToken(authenticateRequest.UserName));
    }
}
