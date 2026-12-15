using System.ComponentModel.DataAnnotations;

namespace CloneEbay.Web.ViewModels;

public class ProfileViewModel
{
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime? CreatedAt { get; set; }
    public string? AvatarUrl { get; set; }

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(100, ErrorMessage = "Username must not exceed 100 characters.")]
    public string Username { get; set; } = "";

    [Display(Name = "New avatar")]
    public IFormFile? AvatarFile { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Current password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "New password is required.")]
    [StringLength(72, MinimumLength = 8, ErrorMessage = "Password must be 8-72 characters.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one letter and one digit.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Please confirm the new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Confirm password does not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm new password")]
    public string ConfirmNewPassword { get; set; } = "";
}
