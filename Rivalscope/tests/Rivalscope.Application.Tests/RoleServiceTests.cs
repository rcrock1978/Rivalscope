using Rivalscope.Application.Services;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class RoleServiceTests
{
    private readonly RoleService _service = new();

    [Theory]
    [InlineData(UserRole.Admin, true)]
    [InlineData(UserRole.Editor, true)]
    [InlineData(UserRole.Viewer, false)]
    public void CanMutate_ReturnsExpected(UserRole role, bool expected)
    {
        Assert.Equal(expected, _service.CanMutate(role));
    }

    [Theory]
    [InlineData(UserRole.Admin, true)]
    [InlineData(UserRole.Editor, false)]
    [InlineData(UserRole.Viewer, false)]
    public void CanManageTeam_ReturnsExpected(UserRole role, bool expected)
    {
        Assert.Equal(expected, _service.CanManageTeam(role));
    }

    [Theory]
    [InlineData(UserRole.Admin, true)]
    [InlineData(UserRole.Editor, true)]
    [InlineData(UserRole.Viewer, true)]
    public void CanView_AllRoles_ReturnsTrue(UserRole role)
    {
        Assert.True(_service.CanView(role));
    }
}
