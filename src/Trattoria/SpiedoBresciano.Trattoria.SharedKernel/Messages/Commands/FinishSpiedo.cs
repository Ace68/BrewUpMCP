using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class FinishSpiedo : Command
{
    public SpiedoId SpiedoId { get; }
    public FinishSpiedo(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
