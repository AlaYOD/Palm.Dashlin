using Abp.Application.Services;
using Palm.Dashlin.Sessions.Dto;
using System.Threading.Tasks;

namespace Palm.Dashlin.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
