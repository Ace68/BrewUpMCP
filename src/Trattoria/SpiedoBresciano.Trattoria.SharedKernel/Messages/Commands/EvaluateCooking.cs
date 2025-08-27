using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class EvaluateCooking : Command
{
    public SpiedoId SpiedoId { get; }
    public EvaluateCooking(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
