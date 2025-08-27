using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class MeatGreased : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public MeatGreased(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
