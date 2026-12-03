using MVC_GymManagement.Repositories;
using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Plans;

namespace MVC_GymManagement.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository , IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            var plansViewModels = _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans.OrderBy(p => p.DurationDays));
            return plansViewModels;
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

            return _mapper.Map<UpdatePlanViewModel>(plan);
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

            _mapper.Map(model, plan);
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
