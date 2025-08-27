using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SpiedoBresciano.Trattoria.Facade.ViewModels;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;
using SpiedoBresciano.Trattoria.Domain.CommandHandlers;

namespace SpiedoBresciano.Trattoria.Facade.Endpoints;

public static class TrattoriaEndpoints
{
    public static IEndpointRouteBuilder MapTrattoriaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1/trattoria").WithTags("Trattoria");

        group.MapGet(string.Empty, () => Results.NoContent());

    group.MapPost("start", async (StartSpiedoRequest request, IValidator<StartSpiedoRequest> validator, StartSpiedoHandler handler) =>
        {
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var command = new StartSpiedo(SpiedoId.New(), request.Birds.Select(b => new SharedKernel.CustomTypes.Bird(b)));
            await handler.HandleAsync(command);

            return Results.Accepted($"/v1/trattoria/spiedi/{command.SpiedoId}");
        });

        group.MapPost("{id}/suspend", async (string id, SuspendSpiedoHandler handler) =>
        {
            await handler.HandleAsync(new SuspendSpiedo(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        group.MapPost("{id}/resume", async (string id, ResumeSpiedoHandler handler) =>
        {
            await handler.HandleAsync(new ResumeSpiedo(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        group.MapPost("{id}/grease", async (string id, GreaseMeatHandler handler) =>
        {
            await handler.HandleAsync(new GreaseMeat(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        group.MapPost("{id}/renew-embers", async (string id, RenewEmbersHandler handler) =>
        {
            await handler.HandleAsync(new RenewEmbers(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        group.MapPost("{id}/evaluate", async (string id, EvaluateCookingHandler handler) =>
        {
            await handler.HandleAsync(new EvaluateCooking(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        group.MapPost("{id}/finish", async (string id, FinishSpiedoHandler handler) =>
        {
            await handler.HandleAsync(new FinishSpiedo(new SpiedoId(id)));
            return Results.Accepted($"/v1/trattoria/spiedi/{id}");
        });

        return endpoints;
    }
}
