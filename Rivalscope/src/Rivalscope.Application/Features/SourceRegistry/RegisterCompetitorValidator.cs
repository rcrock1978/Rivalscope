using FluentValidation;

namespace Rivalscope.Application.Features.SourceRegistry;

public class RegisterCompetitorValidator : AbstractValidator<RegisterCompetitorCommand>
{
    public RegisterCompetitorValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Sources).NotEmpty().WithMessage("At least one source is required");
        RuleForEach(x => x.Sources).ChildRules(src =>
        {
            src.RuleFor(s => s.Url).NotEmpty().Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
                .WithMessage("Source URL must be a valid absolute URL");
        });
    }
}
