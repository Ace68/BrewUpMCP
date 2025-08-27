using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class SpiedoFinished : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public SpiedoFinished(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
