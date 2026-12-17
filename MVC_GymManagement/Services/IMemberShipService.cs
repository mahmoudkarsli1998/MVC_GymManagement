using MVC_GymManagement.ViewModels.Members;
using MVC_GymManagement.ViewModels.MemberShips;
using MVC_GymManagement.ViewModels.Plans;

namespace MVC_GymManagement.Services
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanViewModel>> GetActivePlansForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);

        Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default);
    }
}
