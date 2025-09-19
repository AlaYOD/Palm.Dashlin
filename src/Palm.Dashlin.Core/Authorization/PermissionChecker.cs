using Abp.Authorization;
using Palm.Dashlin.Authorization.Roles;
using Palm.Dashlin.Authorization.Users;

namespace Palm.Dashlin.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
