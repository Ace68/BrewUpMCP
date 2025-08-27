using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class StartSpiedo : Command
{
    public SpiedoId SpiedoId { get; }
    public IReadOnlyList<Bird> Birds { get; }

    public StartSpiedo(SpiedoId spiedoId, IEnumerable<Bird> birds) : base(spiedoId)
    {
        SpiedoId = spiedoId;
        Birds = birds.ToList();
    }
}
