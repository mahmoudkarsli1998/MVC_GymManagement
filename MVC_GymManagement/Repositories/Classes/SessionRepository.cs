using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;

namespace MVC_GymManagement.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _gymDbContext;

        public SessionRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
        {
            return await _gymDbContext.Sessions.AsNoTracking()
                                .Include(s => s.Trainer)
                                .OrderBy(s => s.StartDate)
                                .ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _gymDbContext.Sessions.AsNoTracking()
                                .Include(s => s.Trainer)
                                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
