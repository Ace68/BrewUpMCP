namespace SpiedoBresciano.Rest.Modules;

public class StatusModule : IModule
{
    public bool IsEnabled => true;
    public int Order => 0;

    public IServiceCollection Register(WebApplicationBuilder builder)
    {
        return builder.Services;
    }

    public WebApplication Configure(WebApplication app)
    {
        app.MapGet("/healthz", () => Results.Ok());
        app.MapGet("/ready", () => Results.Ok());
        return app;
    }
}
