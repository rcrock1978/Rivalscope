using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class UserTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var teamId = Guid.NewGuid();
        var user = new User(teamId, "oidc-sub-123", "user@acme.com", UserRole.Admin);

        Assert.Equal(teamId, user.TeamId);
        Assert.Equal("oidc-sub-123", user.ExternalId);
        Assert.Equal("user@acme.com", user.Email);
        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Theory]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Editor)]
    [InlineData(UserRole.Viewer)]
    public void Constructor_AcceptsAllRoles(UserRole role)
    {
        var user = new User(Guid.NewGuid(), "sub", "a@b.com", role);
        Assert.Equal(role, user.Role);
    }
}
