using Abp.MultiTenancy;
using Palm.Dashlin.Authorization.Users;

namespace Palm.Dashlin.MultiTenancy;

public class Tenant : AbpTenant<User>
{
    public Tenant()
    {
    }

    public Tenant(string tenancyName, string name)
        : base(tenancyName, name)
    {
    }
}
