using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class GreaseMeat : Command
{
    public SpiedoId SpiedoId { get; }
    public GreaseMeat(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
