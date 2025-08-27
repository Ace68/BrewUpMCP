using Muflone.Core;
using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

namespace SpiedoBresciano.Trattoria.Domain.CommandHandlers;

public sealed class EvaluateCookingHandler : ICommandHandlerAsync<EvaluateCooking>
{
    public Task HandleAsync(EvaluateCooking command, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
    public void Dispose() { }
}
