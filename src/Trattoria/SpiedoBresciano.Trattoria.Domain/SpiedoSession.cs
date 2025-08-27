using System.Collections.ObjectModel;

namespace SpiedoBresciano.Trattoria.Domain;

public sealed class SpiedoSession
{
    public Guid Id { get; }
    public DateTimeOffset CreatedAt { get; }
    public SpiedoState State { get; private set; }

    // Ingredients purchased before assembling skewer
    private readonly List<string> _ingredients = new();
    public IReadOnlyCollection<string> Ingredients => new ReadOnlyCollection<string>(_ingredients);

    // Operational notes (e.g., renew charcoal, baste meat)
    private readonly List<string> _operations = new();
    public IReadOnlyCollection<string> Operations => new ReadOnlyCollection<string>(_operations);

    // Unexpected issues resolved during cooking
    private readonly List<string> _incidents = new();
    public IReadOnlyCollection<string> Incidents => new ReadOnlyCollection<string>(_incidents);

    public SpiedoSession(Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        CreatedAt = DateTimeOffset.UtcNow;
        State = SpiedoState.Created;
    }

    public void AddIngredient(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ingredient name is required", nameof(name));
        if (_ingredients.Contains(name, StringComparer.OrdinalIgnoreCase)) return; // idempotent
        _ingredients.Add(name);
    }

    public void AssembleGirarrosto()
    {
        EnsureState(SpiedoState.Created);
        if (!_ingredients.Any())
            throw new InvalidOperationException("Cannot assemble without ingredients");

        State = SpiedoState.Assembled;
        _operations.Add("Girarrosto assembled");
    }

    public void Accendi()
    {
        if (State is SpiedoState.Accesso) return; // idempotent
        if (State is not (SpiedoState.Assembled or SpiedoState.Sospeso))
            throw new InvalidOperationException("Spiedo must be assembled or suspended to be started");

        State = SpiedoState.Accesso;
        _operations.Add("Girarrosto started");
    }

    public void UngiCarne(string? note = null)
    {
        EnsureState(SpiedoState.Accesso);
        _operations.Add(string.IsNullOrWhiteSpace(note) ? "Basted meat" : $"Basted meat: {note}");
    }

    public void RinnovaBrace(string? note = null)
    {
        EnsureState(SpiedoState.Accesso);
        _operations.Add(string.IsNullOrWhiteSpace(note) ? "Charcoal renewed" : $"Charcoal renewed: {note}");
    }

    public void Sospendi(string reason)
    {
        if (State is SpiedoState.Sospeso) return; // idempotent
        if (State is not SpiedoState.Accesso)
            throw new InvalidOperationException("Only a running session can be suspended");
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Reason is required", nameof(reason));

        State = SpiedoState.Sospeso;
        _incidents.Add(reason);
    }

    public void RisolviImprevisto(string action)
    {
        if (State is not SpiedoState.Sospeso)
            throw new InvalidOperationException("No incident to resolve");
        if (string.IsNullOrWhiteSpace(action)) throw new ArgumentException("Action is required", nameof(action));

        _operations.Add($"Incident resolved: {action}");
        State = SpiedoState.Assembled; // Return to assembled; caller decides to start again
    }

    public void ValutaCotturaAndTermina(string? note = null)
    {
        if (State is SpiedoState.Terminato) return; // idempotent
        if (State is not SpiedoState.Accesso)
            throw new InvalidOperationException("Cooking must be running to be evaluated and finished");

        _operations.Add(string.IsNullOrWhiteSpace(note) ? "Cooking evaluated" : $"Cooking evaluated: {note}");
        State = SpiedoState.Terminato;
    }

    private void EnsureState(SpiedoState expected)
    {
        if (State != expected)
            throw new InvalidOperationException($"Invalid state. Expected {expected}, current {State}");
    }
}
