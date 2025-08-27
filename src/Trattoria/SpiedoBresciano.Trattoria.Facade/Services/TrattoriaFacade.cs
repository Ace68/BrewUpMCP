using SpiedoBresciano.Trattoria.Domain;
using SpiedoBresciano.Trattoria.Facade.Models;

namespace SpiedoBresciano.Trattoria.Facade.Services;

internal sealed class TrattoriaFacade : ITrattoriaFacade
{
    private readonly ISpiedoRepository _repo;

    public TrattoriaFacade(ISpiedoRepository repo)
    {
        _repo = repo;
    }

    public async Task<SpiedoSessionDto> CreateSessionAsync(CreateSessionRequest request, CancellationToken ct = default)
    {
        var session = new SpiedoSession();
        foreach (var ing in request.Ingredients ?? Array.Empty<string>())
            session.AddIngredient(ing);
        await _repo.SaveAsync(session, ct);
        return ToDto(session);
    }

    public async Task<SpiedoSessionDto?> GetSessionAsync(Guid id, CancellationToken ct = default)
    {
        var s = await _repo.GetAsync(id, ct);
        return s is null ? null : ToDto(s);
    }

    public async Task<IReadOnlyCollection<SpiedoSessionDto>> ListSessionsAsync(CancellationToken ct = default)
    {
        var list = await _repo.ListAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<SpiedoSessionDto> AssembleAsync(Guid id, CancellationToken ct = default)
        => await Update(id, s => s.AssembleGirarrosto(), ct);

    public async Task<SpiedoSessionDto> StartAsync(Guid id, CancellationToken ct = default)
        => await Update(id, s => s.Accendi(), ct);

    public async Task<SpiedoSessionDto> BasteAsync(Guid id, OperationRequest request, CancellationToken ct = default)
        => await Update(id, s => s.UngiCarne(request.Note), ct);

    public async Task<SpiedoSessionDto> RenewCharcoalAsync(Guid id, OperationRequest request, CancellationToken ct = default)
        => await Update(id, s => s.RinnovaBrace(request.Note), ct);

    public async Task<SpiedoSessionDto> SuspendAsync(Guid id, IncidentRequest request, CancellationToken ct = default)
        => await Update(id, s => s.Sospendi(request.Reason), ct);

    public async Task<SpiedoSessionDto> ResolveIncidentAsync(Guid id, ResolveIncidentRequest request, CancellationToken ct = default)
        => await Update(id, s => s.RisolviImprevisto(request.Action), ct);

    public async Task<SpiedoSessionDto> EvaluateAndFinishAsync(Guid id, OperationRequest request, CancellationToken ct = default)
        => await Update(id, s => s.ValutaCotturaAndTermina(request.Note), ct);

    private async Task<SpiedoSessionDto> Update(Guid id, Action<SpiedoSession> action, CancellationToken ct)
    {
        var s = await _repo.GetAsync(id, ct) ?? throw new KeyNotFoundException($"Session {id} not found");
        action(s);
        await _repo.SaveAsync(s, ct);
        return ToDto(s);
    }

    private static SpiedoSessionDto ToDto(SpiedoSession s) => new(
        s.Id,
        s.CreatedAt,
        s.State.ToString(),
        s.Ingredients.ToList(),
        s.Operations.ToList(),
        s.Incidents.ToList());
}
