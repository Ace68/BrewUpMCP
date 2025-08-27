using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SpiedoBresciano.Macelleria.Domain.Planning;
using SpiedoBresciano.Macelleria.Facade.Contracts;

namespace SpiedoBresciano.Macelleria.Facade.Endpoints;

public static class MacelleriaEndpoints
{
    public static IEndpointRouteBuilder MapMacelleriaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1/macelleria").WithTags("Macelleria");

        group.MapGet(string.Empty, () => Results.NoContent());
        group.MapPost("plans", (CreatePlanRequest req, ISpiedoPlanner planner) =>
        {
            var plan = planner.CreatePlan(req.ToDomain());
            return Results.Ok(plan.ToDto());
        });

        return endpoints;
    }
}
