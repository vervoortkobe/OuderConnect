using CardsBot.Core.Models;
using CardsBot.Core.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardsBot.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddRestaurantChatbot(
        this IServiceCollection services)
    {
        services.AddSingleton<Tools.RestaurantTool>();

        services.AddSingleton<AgentChatService>();

        return services;
    }

    public static IServiceCollection AddOuderConnectBot(
        this IServiceCollection services)
    {
        services.AddSingleton<Tools.OuderConnectTool>();

        services.AddSingleton<AgentChatService>();

        return services;
    }
}