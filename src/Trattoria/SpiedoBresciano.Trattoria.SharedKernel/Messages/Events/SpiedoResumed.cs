using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class SpiedoResumed : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public SpiedoResumed(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
