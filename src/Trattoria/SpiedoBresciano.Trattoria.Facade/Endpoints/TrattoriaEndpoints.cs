using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace SpiedoBresciano.Trattoria.Facade.Endpoints;

public static class TrattoriaEndpoints
{
    public static IEndpointRouteBuilder MapTrattoriaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1/trattoria").WithTags("Trattoria");

        group.MapGet(string.Empty, () => Results.NoContent());

        return endpoints;
    }
}
