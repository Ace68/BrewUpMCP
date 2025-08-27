namespace SpiedoBresciano.Rest.Modules;

public class CorsModule : IModule
{
    public bool IsEnabled => true;
    public int Order => 0;

    public IServiceCollection Register(WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });
        return builder.Services;
    }

    public WebApplication Configure(WebApplication app)
    {
        app.UseCors();
        return app;
    }
}
