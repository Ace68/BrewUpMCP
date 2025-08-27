using System.Collections.ObjectModel;
namespace SpiedoBresciano.Macelleria.Domain.Planning;

public record Piece(MeatKind Kind, int WeightGrams);

public class Skewer
{
    public int Index { get; }
    public IReadOnlyList<Piece> Pieces => new ReadOnlyCollection<Piece>(_pieces);

    private readonly List<Piece> _pieces = new();

    public Skewer(int index)
    {
        Index = index;
    }

    public void Add(Piece piece) => _pieces.Add(piece);
}

public record Plan(
    DateTimeOffset CookStart,
    TimeSpan Duration,
    int Skewers,
    IReadOnlyList<Skewer> Layout,
    IReadOnlyList<TimedAction> Timeline
);

public record TimedAction(TimeSpan Offset, string Action, string? Notes = null);
