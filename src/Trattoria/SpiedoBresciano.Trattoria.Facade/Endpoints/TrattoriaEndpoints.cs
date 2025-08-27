using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SpiedoBresciano.Trattoria.Facade.Models;

namespace SpiedoBresciano.Trattoria.Facade.Endpoints;

public static class TrattoriaEndpoints
{
    public static IEndpointRouteBuilder MapTrattoriaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1/trattoria").WithTags("Trattoria");
        group.MapPost("sessions", async (ITrattoriaFacade facade, CreateSessionRequest req, CancellationToken ct) =>
        {
            var dto = await facade.CreateSessionAsync(req, ct);
            return Results.Created($"/v1/trattoria/sessions/{dto.Id}", dto);
        });

        group.MapGet("sessions", async (ITrattoriaFacade facade, CancellationToken ct)
            => Results.Ok(await facade.ListSessionsAsync(ct)));

        group.MapGet("sessions/{id:guid}", async (ITrattoriaFacade facade, Guid id, CancellationToken ct) =>
        {
            var dto = await facade.GetSessionAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        group.MapPost("sessions/{id:guid}/assemble", async (ITrattoriaFacade facade, Guid id, CancellationToken ct)
            => Results.Ok(await facade.AssembleAsync(id, ct)));

        group.MapPost("sessions/{id:guid}/start", async (ITrattoriaFacade facade, Guid id, CancellationToken ct)
            => Results.Ok(await facade.StartAsync(id, ct)));

        group.MapPost("sessions/{id:guid}/baste", async (ITrattoriaFacade facade, Guid id, OperationRequest req, CancellationToken ct)
            => Results.Ok(await facade.BasteAsync(id, req, ct)));

        group.MapPost("sessions/{id:guid}/renew-charcoal", async (ITrattoriaFacade facade, Guid id, OperationRequest req, CancellationToken ct)
            => Results.Ok(await facade.RenewCharcoalAsync(id, req, ct)));

        group.MapPost("sessions/{id:guid}/suspend", async (ITrattoriaFacade facade, Guid id, IncidentRequest req, CancellationToken ct)
            => Results.Ok(await facade.SuspendAsync(id, req, ct)));

        group.MapPost("sessions/{id:guid}/resolve-incident", async (ITrattoriaFacade facade, Guid id, ResolveIncidentRequest req, CancellationToken ct)
            => Results.Ok(await facade.ResolveIncidentAsync(id, req, ct)));

        group.MapPost("sessions/{id:guid}/finish", async (ITrattoriaFacade facade, Guid id, OperationRequest req, CancellationToken ct)
            => Results.Ok(await facade.EvaluateAndFinishAsync(id, req, ct)));

        return endpoints;
    }
}
