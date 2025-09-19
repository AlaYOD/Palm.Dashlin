using System.ComponentModel.DataAnnotations;

namespace Palm.Dashlin.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}