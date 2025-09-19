using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Palm.Dashlin.Roles.Dto;
using System.Threading.Tasks;

namespace Palm.Dashlin.Roles;

public interface IRoleAppService : IAsyncCrudAppService<RoleDto, int, PagedRoleResultRequestDto, CreateRoleDto, RoleDto>
{
    Task<ListResultDto<PermissionDto>> GetAllPermissions();

    Task<GetRoleForEditOutput> GetRoleForEdit(EntityDto input);

    Task<ListResultDto<RoleListDto>> GetRolesAsync(GetRolesInput input);
}
