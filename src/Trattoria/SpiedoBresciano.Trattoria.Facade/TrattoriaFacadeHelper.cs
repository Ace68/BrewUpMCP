using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpiedoBresciano.Trattoria.Infrastructure;
using FluentValidation;
using SpiedoBresciano.Trattoria.Facade.ViewModels;
using SpiedoBresciano.Trattoria.Facade.Validators;

namespace SpiedoBresciano.Trattoria.Facade;

public static class TrattoriaFacadeHelper
{
    public static IServiceCollection AddTrattoriaFacade(this IServiceCollection services, IConfiguration? configuration = null)
    {
        // Infrastructure (Mongo, Muflone handlers)
        if (configuration != null)
            services.AddTrattoriaInfrastructure(configuration);

        // Register services related to the Trattoria facade here if/when needed
    services.AddScoped<IValidator<StartSpiedoRequest>, StartSpiedoRequestValidator>();
        return services;
    }
}
