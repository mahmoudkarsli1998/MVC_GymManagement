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
        
    }
}
