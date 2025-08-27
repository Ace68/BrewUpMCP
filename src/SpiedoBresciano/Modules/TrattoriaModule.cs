using SpiedoBresciano.Trattoria.Facade;
using SpiedoBresciano.Trattoria.Facade.Endpoints;

namespace SpiedoBresciano.Rest.Modules;

public class TrattoriaModule : IModule
{
    public bool IsEnabled => true;
    public int Order => 20;

    public IServiceCollection Register(WebApplicationBuilder builder)
    {
    builder.Services.AddTrattoriaFacade(builder.Configuration);
        return builder.Services;
    }

    public WebApplication Configure(WebApplication app)
    {
        app.MapTrattoriaEndpoints();
        return app;
    }
}
