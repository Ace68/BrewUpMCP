using Muflone.Core;

namespace SpiedoBresciano.Trattoria.SharedKernel.CustomTypes;

public sealed class SpiedoId : DomainId
{
    public SpiedoId(string value) : base(value) { }
    public SpiedoId(Guid value) : base(value.ToString()) { }
    public static SpiedoId New() => new(Guid.NewGuid());
}
