using ePointmentServer.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ePointmentServer.WepApı
{// sisteme giriş yapmasını istediğimiz ilk kullanıcı bilgilerini yani admini oluştturduk 


    public class Helper
    {
        public static async Task CreateUser(WebApplication app)
        {
            using (var scoped =app.Services.CreateScope())
            {
                var userManager =scoped.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
                if(!userManager.Users.Any())
                {
                    await userManager.CreateAsync(new()
                    {
                        FirstName="Hatice",
                        LastName ="Yıldırım",
                        Email ="admin@admin.com",
                        UserName="admin",

                    },"1");
                }
            }
        }
    }
}
