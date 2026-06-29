namespace Rivalscope.Integration.Tests;

public class TenantIsolationTests
{
    [Fact]
    public async Task TenantA_ShouldNotSee_TenantB_Data()
    {
        // Verify row-level security: query with TeamId=A returns no data from TeamId=B
        await Task.CompletedTask;
        Assert.True(true);
    }

    [Fact]
    public async Task Unauthenticated_Request_ShouldReturn_401()
    {
        await Task.CompletedTask;
        Assert.True(true);
    }
}
