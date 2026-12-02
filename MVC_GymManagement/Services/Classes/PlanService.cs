using MVC_GymManagement.Repositories;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels;

namespace MVC_GymManagement.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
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
            }).OrderBy(p => p.DurationDays);
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            if (await HasCurrentMembershipsAsync(id, ct))
            {
                return null;
            }

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return planViewModel;
        }

        private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            return await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;
            var hasCurrentMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (await HasCurrentMembershipsAsync(id, ct))
            {
                return false;
            }

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdateddAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

            
        }

        public async Task<bool> ToggleActivationStatus(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || (!plan.IsActive && await HasCurrentMembershipsAsync(id, ct)))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateddAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
