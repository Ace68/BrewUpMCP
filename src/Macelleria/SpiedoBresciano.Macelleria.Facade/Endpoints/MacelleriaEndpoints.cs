using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace SpiedoBresciano.Macelleria.Facade.Endpoints;

public static class MacelleriaEndpoints
{
    public static IEndpointRouteBuilder MapMacelleriaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1/macelleria").WithTags("Macelleria");

        group.MapGet(string.Empty, () => Results.NoContent());

        return endpoints;
    }
}
