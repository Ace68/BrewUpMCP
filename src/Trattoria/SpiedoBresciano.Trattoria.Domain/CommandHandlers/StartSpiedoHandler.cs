using Muflone.Core;
using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.Domain.Aggregates;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

namespace SpiedoBresciano.Trattoria.Domain.CommandHandlers;

public sealed class StartSpiedoHandler : ICommandHandlerAsync<StartSpiedo>
{
    public Task HandleAsync(StartSpiedo command, CancellationToken cancellationToken = default)
    {
        // Domain behavior would persist via Muflone repository; placeholder instantiation for now.
        var _ = Spiedo.Start(command.SpiedoId, command.Birds);
        return Task.CompletedTask;
    }
    public void Dispose() { }
}
