using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;

namespace MVC_GymManagement.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        //private readonly GymDbContext _context = new GymDbContext();

        // Apply Constructor Injection to get DbContext instance from DI
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        }
    }
}
