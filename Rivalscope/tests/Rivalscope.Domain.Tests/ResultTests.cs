using Rivalscope.Domain;

namespace Rivalscope.Domain.Tests;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsIsSuccess()
    {
        var result = Result<string>.Success("value");
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal("value", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_ReturnsIsFailure()
    {
        var result = Result<string>.Failure("error occurred");
        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Equal("error occurred", result.Error);
    }

    [Fact]
    public void VoidSuccess_ReturnsIsSuccess()
    {
        var result = Result.Success();
        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
    }

    [Fact]
    public void VoidFailure_ReturnsIsFailure()
    {
        var result = Result.Failure("error");
        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
    }
}
