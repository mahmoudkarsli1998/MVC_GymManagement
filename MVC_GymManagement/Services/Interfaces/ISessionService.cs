using MVC_GymManagement.ViewModels.Sessions;
using MVC_GymManagement.ViewModels.Trainers;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<TrainerViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);

        Task<bool> RemoveSessionAsync(int id, CancellationToken ct = default);
    }
}
