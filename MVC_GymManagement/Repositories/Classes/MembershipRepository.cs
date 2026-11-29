using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MembershipRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _gymDbContext.MemberShips.AnyAsync(predicate , ct);

        }
    }
}
