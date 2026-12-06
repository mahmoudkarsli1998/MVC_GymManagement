using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.ViewModels.Members;
using MVC_GymManagement.ViewModels.MemberShips;
using MVC_GymManagement.ViewModels.Plans;

namespace MVC_GymManagement.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository, IMemberRepository memberRepository, IPlanRepository planRepository, IMapper mapper)
        {
           _membershipRepository = membershipRepository;
           _memberRepository = memberRepository;
           _planRepository = planRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // Current Memberships [Active - Upcoming]
            var memberships = await _membershipRepository.GetAllMembershipsWithPlansAsync(m => m.EndDate > now, ct);

            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // Only members without a current (active or upcoming) membership
            var currentMemberships = await _membershipRepository.GetAllMembershipsWithPlansAsync(m => m.EndDate > now, ct);
            var subscribedMemberIds = currentMemberships.Select(m => m.MemberId).ToHashSet();

            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members.Where(m => !subscribedMemberIds.Contains(m.Id)).OrderBy(m => m.Name));
        }

        public async Task<IEnumerable<PlanViewModel>> GetActivePlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            return _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans.Where(p => p.IsActive).OrderBy(p => p.DurationDays));
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            // 1. Member exists
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            // 2. Plan exists & active
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            // 3. No past start date (empty means today)
            var startDate = model.StartDate?.Date ?? DateTime.Today;
            if (startDate < DateTime.Today)
                return false;

            // 4. Queue, don't overlap: the new one starts when the latest one ends
            var now = DateTime.Now;
            var currentMemberships = await _membershipRepository.GetAllMembershipsWithPlansAsync(m => m.MemberId == model.MemberId && m.EndDate > now, ct);
            if (currentMemberships.Any())
            {
                var latestEndDate = currentMemberships.Max(m => m.EndDate);
                if (latestEndDate > startDate)
                    startDate = latestEndDate;
            }

            // 5. Server calculates EndDate
            var membership = _mapper.Map<MemberShip>(model);
            membership.StartDate = startDate;
            membership.EndDate = startDate.AddDays(plan.DurationDays);

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            // 1. Find the current one
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now, tracking: true, ct: ct);
            if (membership is null)
                return false;

            // 2. Not started -> delete
            if (membership.StartDate > now)
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;

            // 3. Active -> end it now, the row stays as history
            membership.EndDate = now;
            membership.UpdateddAt = now;
            return await _membershipRepository.UpdateAsync(ct) > 0;
        }
    }
}
