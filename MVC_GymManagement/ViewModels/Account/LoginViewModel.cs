using System.ComponentModel.DataAnnotations;

namespace MVC_GymManagement.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required (ErrorMessage ="Email is Required")]
        [EmailAddress (ErrorMessage = "Enter a Valid Email")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password is Required")]
        [DataType (DataType.Password)]
        public string Password { get; set; } = default!;
        [Display (Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
