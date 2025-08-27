using Muflone.Messages.Commands;
using SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

namespace SpiedoBresciano.Trattoria.SharedKernel.Messages.Commands;

public sealed class ResumeSpiedo : Command
{
    public SpiedoId SpiedoId { get; }
    public ResumeSpiedo(SpiedoId spiedoId) : base(spiedoId) => SpiedoId = spiedoId;
}
