using System.ComponentModel.DataAnnotations;

namespace MVC_GymManagement.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = default!; 


    }
}
