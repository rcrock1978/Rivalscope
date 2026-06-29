using FluentValidation;

namespace Rivalscope.Application.Features.SourceRegistry;

public class UpdateSourceValidator : AbstractValidator<UpdateSourceCommand>
{
    public UpdateSourceValidator()
    {
        RuleFor(x => x.CompetitorId).NotEmpty();
        RuleFor(x => x.SourceId).NotEmpty();
        RuleFor(x => x.Url).NotEmpty().Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .WithMessage("URL must be a valid absolute URL");
        RuleFor(x => x.Type).NotEmpty().Must(t => Enum.TryParse<Domain.Entities.SourceType>(t, true, out _))
            .WithMessage("Invalid source type. Valid: WebPage, RssFeed, SocialProfile, ApiEndpoint");
    }
}
