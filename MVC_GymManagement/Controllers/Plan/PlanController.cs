using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Repositories;
using MVC_GymManagement.Repositories.Classes;
using MVC_GymManagement.Repositories.Interfaces;

namespace MVC_GymManagement.Controllers.Plan
{
    public class PlanController : Controller
    {
        //private readonly GymDbContext gymDbContext = new GymDbContext();
        //private readonly IPlanRepository _planRepository = new PlanRepository();

        // Injecting the PlanRepository instance into the controller using DI
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;   

        public PlanController(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            // Implementation for editing a plan
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id &&  m.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are current memberships associated with it.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }
    }
}
