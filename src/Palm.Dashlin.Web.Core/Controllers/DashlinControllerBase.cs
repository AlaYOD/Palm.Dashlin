using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace Palm.Dashlin.Controllers
{
    public abstract class DashlinControllerBase : AbpController
    {
        protected DashlinControllerBase()
        {
            LocalizationSourceName = DashlinConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
