using ZiggyCreatures.Caching.Fusion;

namespace SpiedoBresciano.Rest.Modules;

public class CachingModule : IModule
{
    public bool IsEnabled => true;
    public int Order => 0;

    public IServiceCollection Register(WebApplicationBuilder builder)
    {
        builder.Services.AddFusionCache();
        return builder.Services;
    }

    public WebApplication Configure(WebApplication app)
    {
        return app;
    }
}
