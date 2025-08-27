using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class RenewEmbers : Command
{
    public SpiedoId SpiedoId { get; }
    public RenewEmbers(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
