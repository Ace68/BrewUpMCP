using FluentValidation;
using SpiedoBresciano.Trattoria.Facade.ViewModels;

namespace SpiedoBresciano.Trattoria.Facade.Validators;

public sealed class StartSpiedoRequestValidator : AbstractValidator<StartSpiedoRequest>
{
    public StartSpiedoRequestValidator()
    {
        RuleFor(x => x.Birds)
            .NotNull()
            .Must(b => b.Count > 0)
            .WithMessage("At least one bird is required");
    }
}
