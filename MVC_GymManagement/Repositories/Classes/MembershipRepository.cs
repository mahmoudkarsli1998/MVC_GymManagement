using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip> ,  IMembershipRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MembershipRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithPlansAsync(Expression<Func<MemberShip, bool>>? predicate, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _gymDbContext.MemberShips.AsNoTracking()
                .Include(ms => ms.Plan)
                .Include(ms => ms.Member);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(ms => ms.StartDate).ToListAsync(ct);
        }
    }
}
