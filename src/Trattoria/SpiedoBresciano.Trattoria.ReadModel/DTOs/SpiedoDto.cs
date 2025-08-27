namespace SpiedoBresciano.Trattoria.ReadModel.DTOs;

public sealed class SpiedoDto
{
    public string Id { get; set; } = default!;
    public string State { get; set; } = default!;
    public List<string> Birds { get; set; } = new();
    public DateTimeOffset StartedAt { get; set; }
}
