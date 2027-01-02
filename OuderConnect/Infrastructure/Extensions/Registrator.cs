using Application.Interfaces;
using Infrastructure.Contexts;
using Infrastructure.Repositories;
using Infrastructure.UOW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class Registrator
{
    public static IServiceCollection RegisterInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.RegisterDbContext(connectionString);
        services.RegisterRepositories();
        return services;
    }

    public static IServiceCollection RegisterDbContext(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OuderConnectContext>(options =>
            options.UseSqlite(connectionString));
        return services;
    }

    public static IServiceCollection RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOuderRepository, OuderRepository>();
        services.AddScoped<IKindRepository, KindRepository>();
        services.AddScoped<ILeerkrachtRepository, LeerkrachtRepository>();
        services.AddScoped<IVakRepository, VakRepository>();
        services.AddScoped<IAfspraakRepository, AfspraakRepository>();
        services.AddScoped<IResultaatRepository, ResultaatRepository>();
        return services;
    }
}
