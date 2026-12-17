using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Plans;

namespace MVC_GymManagement.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;


        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModel = await _planService.GetAllPlansAsync(ct);

            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            // Implementation for editing a plan
            var planViewModel  = await _planService.GetPlanToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are current memberships associated with it or the plan does not exist.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan , CancellationToken ct) 
        {
            if(!ModelState.IsValid) return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if(!result)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are current memberships associated with it or the plan does not exist.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        #region Toggle Plan Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationStatus(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
