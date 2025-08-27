using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class SpiedoSuspended : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public SpiedoSuspended(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
