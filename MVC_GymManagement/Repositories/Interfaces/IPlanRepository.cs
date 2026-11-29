using MVC_GymManagement.Entities;

namespace MVC_GymManagement.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
    }
}
