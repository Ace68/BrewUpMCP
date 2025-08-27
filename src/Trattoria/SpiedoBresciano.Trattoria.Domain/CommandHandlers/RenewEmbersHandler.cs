using Muflone.Core;
using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

namespace SpiedoBresciano.Trattoria.Domain.CommandHandlers;

public sealed class RenewEmbersHandler : ICommandHandlerAsync<RenewEmbers>
{
    public Task HandleAsync(RenewEmbers command, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
    public void Dispose() { }
}
