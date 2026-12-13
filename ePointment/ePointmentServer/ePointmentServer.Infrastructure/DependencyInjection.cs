using ePointmentServer.Application.Services;
using ePointmentServer.Domain.Entities;
using ePointmentServer.Domain.Repositories;
using ePointmentServer.Infrastructure.Context;
using ePointmentServer.Infrastructure.Repositories;
using ePointmentServer.Infrastructure.Services;
using GenericRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePointmentServer.Infrastructure
{
    public   static class DependencyInjection
    {
        public static IServiceCollection  AddInfrastructure(this IServiceCollection service,IConfiguration configuration )
        {    //bu kısımda veri tabanını tanımlıyoruz noırmalde bu kısmı program cs de yaparız ama burda yapmayı da öğrndilk 
            service.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
            
            });
            //bu kısımda da Identity özelliklerini  kullandığımız için bu kısmı aktif ediyorız 

            service.AddIdentity<AppUser, AppRole>(action =>
            {

                action.Password.RequiredLength = 1;
                action.Password.RequireUppercase = false;
                action.Password.RequireLowercase = false;
                action.Password.RequireDigit = false;


            }).AddEntityFrameworkStores<ApplicationDbContext>();
            //bu kısımda da intefaceler için classlar yaptık ya işte onları aktif ediyoruz yani t<anımlıyoruz
            service.AddScoped<IUnitOfWork>(srv => srv.GetRequiredService<ApplicationDbContext>());
            service.AddScoped<IAppointmentRepository, AppointmentRepository>();
            service.AddScoped<IPatientRepository,PatientRepository>();
            service.AddScoped<IDoctorRepository, DoctorRepository>();
            service.AddScoped<IJwtProvider, JwtProvider>();
            return service;
        }
    }
}
