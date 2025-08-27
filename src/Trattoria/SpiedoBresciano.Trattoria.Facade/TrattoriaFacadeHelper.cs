using Microsoft.Extensions.DependencyInjection;
using SpiedoBresciano.Trattoria.Facade.Services;

namespace SpiedoBresciano.Trattoria.Facade;

public static class TrattoriaFacadeHelper
{
    public static IServiceCollection AddTrattoriaFacade(this IServiceCollection services)
    {
    services.AddSingleton<ISpiedoRepository, InMemorySpiedoRepository>();
    services.AddSingleton<ITrattoriaFacade, TrattoriaFacade>();
    return services;
    }
}
