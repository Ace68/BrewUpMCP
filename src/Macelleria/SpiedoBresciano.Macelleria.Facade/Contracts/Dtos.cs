using SpiedoBresciano.Macelleria.Domain.Planning;

namespace SpiedoBresciano.Macelleria.Facade.Contracts;

public record CreatePlanRequest(int Skewers = 6, int PiecesPerSkewer = 15, DateTimeOffset? ServeAt = null, int? DurationMinutes = null);

public record PlanResponse(
    DateTimeOffset CookStart,
    int DurationMinutes,
    int Skewers,
    IReadOnlyList<SkewerDto> Layout,
    IReadOnlyList<TimedActionDto> Timeline
);

public record SkewerDto(int Index, IReadOnlyList<PieceDto> Pieces);
public record PieceDto(string Kind, int WeightGrams);
public record TimedActionDto(int OffsetMinutes, string Action, string? Notes);

public static class Mapping
{
    public static PlanRequest ToDomain(this CreatePlanRequest req) => new(
        req.Skewers,
        req.PiecesPerSkewer,
        req.ServeAt,
        req.DurationMinutes.HasValue ? TimeSpan.FromMinutes(req.DurationMinutes.Value) : null
    );

    public static PlanResponse ToDto(this Plan plan)
    {
        return new PlanResponse(
            plan.CookStart,
            (int)plan.Duration.TotalMinutes,
            plan.Skewers,
            plan.Layout.Select(s => new SkewerDto(s.Index, s.Pieces.Select(p => new PieceDto(p.Kind.ToString(), p.WeightGrams)).ToList())).ToList(),
            plan.Timeline.Select(t => new TimedActionDto((int)t.Offset.TotalMinutes, t.Action, t.Notes)).ToList()
        );
    }
}
