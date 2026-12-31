using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OuderConnect.DAL.Contexts;
using OuderConnect.DAL.Repositories;
using OuderConnect.DAL.UOW;

namespace OuderConnect.DAL.Extensions
{
    public static class Registrator
    {
        public static IServiceCollection RegisterDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<OuderConnectContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("Default") ?? "Data Source=ouderconnect.db"));

            services.AddScoped<IOuderRepository, OuderRepository>();
            services.AddScoped<IKindRepository, KindRepository>();
            services.AddScoped<IAfspraakRepository, AfspraakRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}