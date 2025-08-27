using Muflone.Core;
using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

namespace SpiedoBresciano.Trattoria.Domain.CommandHandlers;

public sealed class GreaseMeatHandler : ICommandHandlerAsync<GreaseMeat>
{
    public Task HandleAsync(GreaseMeat command, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
    public void Dispose() { }
}
