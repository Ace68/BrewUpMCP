using Muflone.Core;
using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

namespace SpiedoBresciano.Trattoria.Domain.CommandHandlers;

public sealed class SuspendSpiedoHandler : ICommandHandlerAsync<SuspendSpiedo>
{
    public Task HandleAsync(SuspendSpiedo command, CancellationToken cancellationToken = default)
    {
        // Persistence omitted; event publication handled by infrastructure in real app
        return Task.CompletedTask;
    }
    public void Dispose() { }
}
