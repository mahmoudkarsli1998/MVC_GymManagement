using MVC_GymManagement.Entities;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> AddAsync(Member entity, CancellationToken ct = default);

        // Edit 

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false , CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        // Delete

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
