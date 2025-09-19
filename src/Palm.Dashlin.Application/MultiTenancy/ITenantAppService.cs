using Abp.Application.Services;
using Palm.Dashlin.MultiTenancy.Dto;

namespace Palm.Dashlin.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

