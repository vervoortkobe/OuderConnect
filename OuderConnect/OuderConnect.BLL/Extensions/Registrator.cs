using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OuderConnect.BLL.AutoMapper;
using OuderConnect.BLL.Interfaces;
using OuderConnect.BLL.Services;

namespace OuderConnect.BLL.Extensions
{
    public static class Registrator
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IMapper>(_ =>
            {
                var mapperConfiguration = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance);
                return mapperConfiguration.CreateMapper();
            });

            services.AddScoped<IOuderService, OuderService>();
            services.AddScoped<IKindService, KindService>();
            services.AddScoped<IAfspraakService, AfspraakService>();

            return services;
        }
    }
}
