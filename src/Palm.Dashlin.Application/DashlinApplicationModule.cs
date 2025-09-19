using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Palm.Dashlin.Authorization;

namespace Palm.Dashlin;

[DependsOn(
    typeof(DashlinCoreModule),
    typeof(AbpAutoMapperModule))]
public class DashlinApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<DashlinAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(DashlinApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
