using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories;
using MVC_GymManagement.Repositories.Classes;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.ViewModels;

namespace MVC_GymManagement.Controllers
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
            var plansViewModel = plans.Select(p => new PlanViewModel()
             {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price
            });
            return View(plansViewModel);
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

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan , CancellationToken ct) 
        {
            if(!ModelState.IsValid) return  View(updatedPlan);
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are current memberships associated with it.";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdateddAt = DateTime.Now; 

            var result = await _planRepository.UpdateAsync(ct) > 0;

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Plan Failed to Update");
                return View(updatedPlan);
            }
        }
    }
}
