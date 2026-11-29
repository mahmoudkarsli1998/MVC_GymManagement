using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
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

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            return View(plans);
        }
    }
}
