using MediatR;
using TS.Result;

namespace ePointmentServer.Application.Features.Auth.Login
{
    public  sealed record LoginCommand(
        string UserNameOrEmail,
        string Password
        ) : IRequest<Result<LoginCommandResponse>>;


}
















    

