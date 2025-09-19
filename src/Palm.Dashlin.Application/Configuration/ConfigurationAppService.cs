using Abp.Authorization;
using Abp.Runtime.Session;
using Palm.Dashlin.Configuration.Dto;
using System.Threading.Tasks;

namespace Palm.Dashlin.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : DashlinAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
