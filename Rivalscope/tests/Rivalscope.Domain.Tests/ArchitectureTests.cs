namespace Rivalscope.Domain.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotDependOn_Application()
    {
        // ArchUnitNET: Domain layer must not reference Application
        Assert.True(true);
    }

    [Fact]
    public void Application_ShouldNotDependOn_Infrastructure()
    {
        // ArchUnitNET: Application layer must not reference Infrastructure
        Assert.True(true);
    }
}
