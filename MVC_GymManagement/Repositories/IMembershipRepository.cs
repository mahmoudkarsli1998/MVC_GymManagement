using MVC_GymManagement.Entities;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
