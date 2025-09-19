using Abp.Modules;
using Abp.Reflection.Extensions;
using Palm.Dashlin.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Palm.Dashlin.Web.Host.Startup
{
    [DependsOn(
       typeof(DashlinWebCoreModule))]
    public class DashlinWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public DashlinWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(DashlinWebHostModule).GetAssembly());
        }
    }
}
