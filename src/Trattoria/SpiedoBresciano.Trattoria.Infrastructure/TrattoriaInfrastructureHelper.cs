using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using SpiedoBresciano.Trattoria.Domain.CommandHandlers;
using SpiedoBresciano.Trattoria.ReadModel.EventHandlers;

namespace SpiedoBresciano.Trattoria.Infrastructure;

public static class TrattoriaInfrastructureHelper
{
    public static IServiceCollection AddTrattoriaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // MongoDB
        var mongoConn = configuration.GetConnectionString("Mongo") ?? "mongodb://localhost:27017";
        var mongoClient = new MongoClient(mongoConn);
        services.AddSingleton<IMongoClient>(mongoClient);
        services.AddSingleton(sp => mongoClient.GetDatabase("spiedo_bresciano"));

    // Register handlers (manual DI)
    services.AddTransient<StartSpiedoHandler>();
    services.AddTransient<SpiedoStartedHandler>();
    services.AddTransient<SuspendSpiedoHandler>();
    services.AddTransient<ResumeSpiedoHandler>();
    services.AddTransient<GreaseMeatHandler>();
    services.AddTransient<RenewEmbersHandler>();
    services.AddTransient<EvaluateCookingHandler>();
    services.AddTransient<FinishSpiedoHandler>();

        return services;
    }
}
