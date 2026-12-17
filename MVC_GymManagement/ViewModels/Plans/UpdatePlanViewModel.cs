using System.ComponentModel.DataAnnotations;

namespace MVC_GymManagement.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;
        [Required (ErrorMessage ="Desc is required")]
        [StringLength(200, MinimumLength =5, ErrorMessage ="Desc Must be Between 5 & 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1,365 , ErrorMessage = "DurationDays must be between 1 & 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }
        [Display(Name = "Price (EGP)")]
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price must be Greater than 0")]
        public decimal Price { get; set; }
    }
}
