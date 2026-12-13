using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace ePointmentServer.Application
{
    public static  class DependencyInjection
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            });


            return services;
        }

    }
}
