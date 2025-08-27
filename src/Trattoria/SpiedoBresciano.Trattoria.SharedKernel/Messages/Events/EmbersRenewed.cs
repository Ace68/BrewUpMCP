using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class EmbersRenewed : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public EmbersRenewed(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
