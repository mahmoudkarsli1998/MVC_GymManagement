using AutoMapper;
using MVC_GymManagement.Repositories;
using MVC_GymManagement.ViewModels.MemberShips;

namespace MVC_GymManagement.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository , IMapper mapper)
        {
           _membershipRepository = membershipRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            // Get All Memberships [Active - Expired - upcoming]
            var allMemberships = await _membershipRepository.GetAllMembershipsWithPlansAsync(null, ct);

            return _mapper.Map<IEnumerable<MemberShipViewModel>>(allMemberships);
        }
    }
}
