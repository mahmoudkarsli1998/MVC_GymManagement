using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithPlansAsync(Expression<Func<MemberShip, bool>>? predicate, CancellationToken ct = default);
    }
}
