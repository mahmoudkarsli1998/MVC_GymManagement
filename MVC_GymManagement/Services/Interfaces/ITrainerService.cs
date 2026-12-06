using MVC_GymManagement.ViewModels.Trainers;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateTrainerDetailsAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

        Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default);
    }
}
