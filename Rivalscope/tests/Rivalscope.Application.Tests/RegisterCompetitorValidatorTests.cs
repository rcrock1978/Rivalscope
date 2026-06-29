using Rivalscope.Application.Features.SourceRegistry;

namespace Rivalscope.Application.Tests;

public class RegisterCompetitorValidatorTests
{
    private readonly RegisterCompetitorValidator _validator = new();

    [Fact]
    public void ValidRequest_PassesValidation()
    {
        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "Acme Corp", null,
            new List<SourceInput>
            {
                new("https://acme.com/pricing", "webPage", 6)
            });

        var result = _validator.Validate(command);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyName_FailsValidation()
    {
        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "", null,
            new List<SourceInput>
            {
                new("https://acme.com", "webPage", null)
            });

        var result = _validator.Validate(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public void NoSources_FailsValidation()
    {
        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "Acme", null, new List<SourceInput>());

        var result = _validator.Validate(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Sources");
    }

    [Fact]
    public void InvalidUrl_FailsValidation()
    {
        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "Acme", null,
            new List<SourceInput>
            {
                new("not-a-url", "webPage", null)
            });

        var result = _validator.Validate(command);
        Assert.False(result.IsValid);
    }
}
