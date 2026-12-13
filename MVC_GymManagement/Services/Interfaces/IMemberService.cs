using MVC_GymManagement.ViewModels.Members;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        // Edit 

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberID, CancellationToken ct = default);

        Task<bool> UpdateMemberDetailsAsync(int memberID, UpdateMemberViewModel model, CancellationToken ct = default);

        // Delete

        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);

        // Photo

        Task<(Stream Stream, string ContentType)?> GetMemberPhotoAsync(int id, CancellationToken ct = default);
    }
}
