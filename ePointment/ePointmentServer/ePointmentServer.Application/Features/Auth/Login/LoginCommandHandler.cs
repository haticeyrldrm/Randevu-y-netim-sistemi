using ePointmentServer.Application.Services;
using ePointmentServer.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace ePointmentServer.Application.Features.Auth.Login
{
    internal sealed class LoginCommandHandler(
        UserManager<AppUser> userManager,
        IJwtProvider jwtProvider) : IRequestHandler<LoginCommand, Result<LoginCommandResponse>>
    {
        public async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            AppUser? appuser = await userManager.Users.FirstOrDefaultAsync(p =>
            p.UserName == request.UserNameOrEmail ||
            p.Email == request.UserNameOrEmail, cancellationToken);

            if (appuser is null)
            {
                return Result<LoginCommandResponse>.Failure("user not found");
            }
            bool isPasswordCorrect = await userManager.CheckPasswordAsync(appuser, request.Password);

            if(!isPasswordCorrect )
            {
                return Result<LoginCommandResponse>.Failure("Password is wrong");
            }
            return Result<LoginCommandResponse>.Succeed(new(jwtProvider.CreateToken(appuser)));


        }


    }


}
















    

