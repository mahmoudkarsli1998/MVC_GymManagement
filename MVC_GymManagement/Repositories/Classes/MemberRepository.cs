using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>,  IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
           _dbContext = dbContext;
        }

     
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking()
                                .Include(m => m.MemberSubscriptions
                                .Where(ms => ms.StartDate <= now && ms.EndDate >= now)
                                .OrderBy(ms => ms.StartDate)
                                .Take(1))
                                .ThenInclude(ms => ms.Plan)
                                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

       
    }
}
