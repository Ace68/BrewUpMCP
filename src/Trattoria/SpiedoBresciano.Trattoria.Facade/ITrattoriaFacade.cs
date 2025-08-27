using SpiedoBresciano.Trattoria.Facade.Models;

namespace SpiedoBresciano.Trattoria.Facade;

public interface ITrattoriaFacade
{
	Task<SpiedoSessionDto> CreateSessionAsync(CreateSessionRequest request, CancellationToken ct = default);
	Task<SpiedoSessionDto?> GetSessionAsync(Guid id, CancellationToken ct = default);
	Task<IReadOnlyCollection<SpiedoSessionDto>> ListSessionsAsync(CancellationToken ct = default);

	Task<SpiedoSessionDto> AssembleAsync(Guid id, CancellationToken ct = default);
	Task<SpiedoSessionDto> StartAsync(Guid id, CancellationToken ct = default);
	Task<SpiedoSessionDto> BasteAsync(Guid id, OperationRequest request, CancellationToken ct = default);
	Task<SpiedoSessionDto> RenewCharcoalAsync(Guid id, OperationRequest request, CancellationToken ct = default);
	Task<SpiedoSessionDto> SuspendAsync(Guid id, IncidentRequest request, CancellationToken ct = default);
	Task<SpiedoSessionDto> ResolveIncidentAsync(Guid id, ResolveIncidentRequest request, CancellationToken ct = default);
	Task<SpiedoSessionDto> EvaluateAndFinishAsync(Guid id, OperationRequest request, CancellationToken ct = default);
}
