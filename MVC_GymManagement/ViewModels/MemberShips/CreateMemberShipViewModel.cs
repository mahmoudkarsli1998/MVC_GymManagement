using System.ComponentModel.DataAnnotations;

namespace MVC_GymManagement.ViewModels.MemberShips
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Member is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Member is required")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Plan is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Plan is required")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        // Optional: empty means today
        [DataType(DataType.Date)]
        [Display(Name = "Start date")]
        public DateTime? StartDate { get; set; }
    }
}
