using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace SpiedoBresciano.Rest.Modules;

public class AuthenticationModule : IModule
{
    public bool IsEnabled => false; // enable when AAD configured
    public int Order => 0;

    public IServiceCollection Register(WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        return builder.Services;
    }

    public WebApplication Configure(WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        return app;
    }
}
