using ePointmentServer.Domain.Entities;

namespace ePointmentServer.Application.Services
{
    public  interface IJwtProvider
    {
        string CreateToken(AppUser user);
    }
}
