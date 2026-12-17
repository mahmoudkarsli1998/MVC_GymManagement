using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Analytics;

namespace MVC_GymManagement.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IPlanRepository _planRepo;

        public AnalyticsService(
            IGenericRepository<Member> memberRepo ,
            IGenericRepository<Trainer> trainerRepo,
            IGenericRepository<Session> sessionRepo,
            IPlanRepository planRepo
            )
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _planRepo = planRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var allPlans = await _planRepo.GetAllPlansAsync(ct);

            var activePlans =  allPlans.Where(p => p.IsActive);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(m => m.MemberSubscriptions
                .Any(s => s.StartDate <= now && s.EndDate > now ), ct),
                TotalTrainers = await _trainerRepo.CountAsync(ct:ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessionRepo.CountAsync(s => s.StartDate > now , ct),
                OngoingSessions = await _sessionRepo.CountAsync(s => s.StartDate <= now && s.EndDate > now , ct),
                CompletedSessions = await _sessionRepo.CountAsync(s => s.EndDate <= now, ct),
            };
        }
    }
}
