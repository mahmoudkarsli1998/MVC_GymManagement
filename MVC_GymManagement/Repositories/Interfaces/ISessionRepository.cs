using MVC_GymManagement.Entities;

namespace MVC_GymManagement.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);

        Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default);
    }
}
