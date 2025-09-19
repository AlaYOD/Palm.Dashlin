using System.ComponentModel.DataAnnotations;

namespace Palm.Dashlin.Configuration.Dto;

public class ChangeUiThemeInput
{
    [Required]
    [StringLength(32)]
    public string Theme { get; set; }
}
