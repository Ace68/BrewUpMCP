using SpiedoBresciano.Trattoria.Domain;

namespace SpiedoBresciano.Trattoria.Facade.Services;

public interface ISpiedoRepository
{
    Task<SpiedoSession?> GetAsync(Guid id, CancellationToken ct = default);
    Task SaveAsync(SpiedoSession session, CancellationToken ct = default);
    Task<IReadOnlyCollection<SpiedoSession>> ListAsync(CancellationToken ct = default);
}

internal sealed class InMemorySpiedoRepository : ISpiedoRepository
{
    private readonly Dictionary<Guid, SpiedoSession> _store = new();

    public Task<SpiedoSession?> GetAsync(Guid id, CancellationToken ct = default)
    {
        _store.TryGetValue(id, out var value);
        return Task.FromResult(value);
    }

    public Task SaveAsync(SpiedoSession session, CancellationToken ct = default)
    {
        _store[session.Id] = session;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<SpiedoSession>> ListAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyCollection<SpiedoSession>)_store.Values.ToList());
}
