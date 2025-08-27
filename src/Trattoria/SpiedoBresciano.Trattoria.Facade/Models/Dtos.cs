namespace SpiedoBresciano.Trattoria.Facade.Models;

public sealed record CreateSessionRequest(IEnumerable<string> Ingredients);
public sealed record OperationRequest(string? Note);
public sealed record IncidentRequest(string Reason);
public sealed record ResolveIncidentRequest(string Action);

public sealed record SpiedoSessionDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    string State,
    IReadOnlyCollection<string> Ingredients,
    IReadOnlyCollection<string> Operations,
    IReadOnlyCollection<string> Incidents);
