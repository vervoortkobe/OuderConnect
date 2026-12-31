using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.BLL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace OuderConnect.BLL.Extensions
{
    public static class Registrator
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IOuderService, OuderService>();
            services.AddScoped<IKindService, KindService>();
            services.AddScoped<IAfspraakService, AfspraakService>();

            return services;
        }
    }
}