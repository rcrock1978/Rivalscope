using FluentValidation;

namespace Rivalscope.Application.Features.SourceRegistry;

public class UpdateCompetitorValidator : AbstractValidator<UpdateCompetitorCommand>
{
    public UpdateCompetitorValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
