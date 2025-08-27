using Microsoft.Extensions.DependencyInjection;
using SpiedoBresciano.Macelleria.Domain.Planning;

namespace SpiedoBresciano.Macelleria.Facade;

public static class MacelleriaFacadeHelper
{
    public static IServiceCollection AddMacelleriaFacade(this IServiceCollection services)
    {
    // Register services related to the Macelleria facade here if/when needed
    services.AddSingleton<ISpiedoPlanner, SpiedoPlanner>();
    return services;
    }
}
