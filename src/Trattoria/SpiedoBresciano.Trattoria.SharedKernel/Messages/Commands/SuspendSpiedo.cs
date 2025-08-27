using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class SuspendSpiedo : Command
{
    public SpiedoId SpiedoId { get; }
    public SuspendSpiedo(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
