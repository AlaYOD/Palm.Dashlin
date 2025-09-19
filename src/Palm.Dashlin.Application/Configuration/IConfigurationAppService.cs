using Palm.Dashlin.Configuration.Dto;
using System.Threading.Tasks;

namespace Palm.Dashlin.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
