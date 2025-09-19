using Abp.MultiTenancy;
using System.ComponentModel.DataAnnotations;

namespace Palm.Dashlin.Authorization.Accounts.Dto;

public class IsTenantAvailableInput
{
    [Required]
    [StringLength(AbpTenantBase.MaxTenancyNameLength)]
    public string TenancyName { get; set; }
}
