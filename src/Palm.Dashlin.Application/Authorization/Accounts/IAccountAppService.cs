using Abp.Application.Services;
using Palm.Dashlin.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace Palm.Dashlin.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
