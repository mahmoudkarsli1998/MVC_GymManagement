using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymManagement.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct) : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().ToListAsync(ct);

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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Error while saving changes: {ex.InnerException?.Message ?? ex.Message}");
                return 0;
            }
        }
    }
}
