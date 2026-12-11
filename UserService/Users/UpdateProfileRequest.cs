using System.ComponentModel.DataAnnotations;

namespace UserService.Users;

public class UpdateProfileRequest
{
    [Required, MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;
}
