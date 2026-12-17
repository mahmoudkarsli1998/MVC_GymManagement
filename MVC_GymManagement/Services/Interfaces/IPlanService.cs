using MVC_GymManagement.ViewModels.Plans;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);

        Task<bool> ToggleActivationStatus(int id, CancellationToken ct = default);
    }
}
