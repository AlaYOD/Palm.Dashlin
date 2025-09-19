using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Palm.Dashlin.Configuration;
using Palm.Dashlin.EntityFrameworkCore;
using Palm.Dashlin.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace Palm.Dashlin.Migrator;

[DependsOn(typeof(DashlinEntityFrameworkModule))]
public class DashlinMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public DashlinMigratorModule(DashlinEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(DashlinMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            DashlinConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(DashlinMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
