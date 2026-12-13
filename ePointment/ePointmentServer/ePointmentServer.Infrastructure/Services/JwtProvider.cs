using ePointmentServer.Application.Services;
using ePointmentServer.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ePointmentServer.Infrastructure.Services
{
    internal sealed class JwtProvider : IJwtProvider
    {
        public string CreateToken(AppUser user)
        {
            List<Claim> claims = new()
            {
              new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
              new Claim(ClaimTypes.Name,user.FullName),
              new Claim(ClaimTypes.Email,user.UserName??string.Empty),
              new Claim("UserName",user.UserName??string.Empty),
            };
            DateTime expires = DateTime.Now.AddDays(1);

            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes("dsrfffffdede4t5g6yyg43gtyu7ıılş..jklıloşpi,hjtg6765gegr"));
            SigningCredentials signingCredentials =new(securityKey,SecurityAlgorithms.HmacSha512);
            JwtSecurityToken securityToken = new(
               issuer: "Hatice yıldırım",//uygulamayı kim yaptı 
               audience: "eAppointmnet",//uygulmayı kim kullanacak  site adi kişi adı canımız ne istiyorsa yazabiliriz 
               claims: claims,//tokena birden fazla değer ekleyebiliyoruz
               notBefore: DateTime.Now, //token ne zaman başlanıcak kullanıcı tarafından kullnaılmaya
               expires:expires,//token ne zaman sonlanacak 
               signingCredentials: signingCredentials); //uygulmamanın şifresini yani anahtarını istiyoruz burda 
            JwtSecurityTokenHandler handler = new();
            string token =handler.WriteToken(securityToken);
          
            return token;

        }
    }
}
