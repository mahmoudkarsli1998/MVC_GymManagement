using MVC_GymManagement.Entities;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);




    }
}
