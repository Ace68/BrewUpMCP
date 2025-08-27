using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class CookingEvaluated : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public bool IsReady { get; }
    public CookingEvaluated(SpiedoId spiedoId, bool isReady) : base(spiedoId)
    {
        SpiedoId = spiedoId;
        IsReady = isReady;
    }
}
