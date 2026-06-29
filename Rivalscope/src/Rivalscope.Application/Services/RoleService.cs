using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Services;

public class RoleService
{
    public bool CanMutate(UserRole role) => role is UserRole.Admin or UserRole.Editor;
    public bool CanManageTeam(UserRole role) => role is UserRole.Admin;
    public bool CanView(UserRole role) => true;
}
