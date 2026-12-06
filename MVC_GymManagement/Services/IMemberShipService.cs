using MVC_GymManagement.ViewModels.MemberShips;

namespace MVC_GymManagement.Services
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
    }
}
