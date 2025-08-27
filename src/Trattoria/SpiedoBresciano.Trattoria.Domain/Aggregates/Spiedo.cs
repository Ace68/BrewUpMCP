using Muflone.Core; 
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

namespace SpiedoBresciano.Trattoria.Domain.Aggregates;

public enum SpiedoState { Created, Acceso, Sospeso, Terminato }

public sealed class Spiedo : AggregateRoot
{
    public SpiedoState State { get; private set; } = SpiedoState.Created;
    private readonly List<Bird> _birds = new();
    public IReadOnlyList<Bird> Birds => _birds;
    public SpiedoId? SpiedoId { get; private set; }

    public Spiedo() {}

    private void Apply(SpiedoStarted @event)
    {
        SpiedoId = @event.SpiedoId;
        _birds.Clear();
        _birds.AddRange(@event.Birds);
        State = SpiedoState.Acceso;
    }

    public static Spiedo Start(SpiedoId id, IEnumerable<Bird> birds)
    {
    var agg = new Spiedo();
    var ev = new SpiedoStarted(id, DateTimeOffset.UtcNow, birds);
    agg.Apply(ev);
    return agg;
    }
}
