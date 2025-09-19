using Abp.Application.Features;
using Abp.Domain.Repositories;
using Abp.MultiTenancy;
using Palm.Dashlin.Authorization.Users;
using Palm.Dashlin.Editions;

namespace Palm.Dashlin.MultiTenancy;

public class TenantManager : AbpTenantManager<Tenant, User>
{
    public TenantManager(
        IRepository<Tenant> tenantRepository,
        IRepository<TenantFeatureSetting, long> tenantFeatureRepository,
        EditionManager editionManager,
        IAbpZeroFeatureValueStore featureValueStore)
        : base(
            tenantRepository,
            tenantFeatureRepository,
            editionManager,
            featureValueStore)
    {
    }
}
