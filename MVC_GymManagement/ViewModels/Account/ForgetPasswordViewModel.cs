using System.ComponentModel.DataAnnotations;

namespace MVC_GymManagement.ViewModels.Account
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter a Valid Email")]
        public string Email { get; set; } = default!;
    }
}
