using Muflone.Messages.Events;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

public sealed class SpiedoStarted : DomainEvent
{
    public SpiedoId SpiedoId { get; }
    public DateTimeOffset StartedAt { get; }
    public IReadOnlyList<Bird> Birds { get; }

    public SpiedoStarted(SpiedoId spiedoId, DateTimeOffset startedAt, IEnumerable<Bird> birds) : base(spiedoId)
    {
        SpiedoId = spiedoId;
        StartedAt = startedAt;
        Birds = birds.ToList();
    }
}
