using MVC_GymManagement.Repositories.Interfaces;
using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Members;
using MVC_GymManagement.Repositories;

namespace MVC_GymManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;

        private const string PhotoFolder = "members";

        public MemberService(IMemberRepository memberRepository, IMapper mapper , IMembershipRepository membershipRepository, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;


        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            if (model.PhotoFile is not null)
            {
                using var photoStream = model.PhotoFile.OpenReadStream();
                var photoName = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotoFolder, ct);
                if (photoName is null)
                    return false;

                member.Photo = photoName;
            }

            var result = await _memberRepository.AddAsync(member, ct);

            // DB save failed after the upload: delete the file we just saved
            if (result <= 0 && member.Photo is not null)
                _attachmentService.Delete(member.Photo, PhotoFolder);

            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var membersViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return membersViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(id, now, ct);
            if (member is null)
            {
                return null;
            }
            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
                viewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";

            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberID, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberID, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking:true  , ct:ct);
            if (member is null) return false;

            var now = DateTime.Now;
            if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;

            // Member deleted: delete their photo too
            if (result && member.Photo is not null)
                _attachmentService.Delete(member.Photo, PhotoFolder);

            return result;
        }

        public async Task<(Stream Stream, string ContentType)?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, ct: ct);
            if (member?.Photo is null)
                return null;

            return _attachmentService.GetFile(member.Photo, PhotoFolder);
        }

        public async Task<bool> UpdateMemberDetailsAsync(int memberID, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberID, tracking: true, ct: ct);

            if (member is null) return false;

            if(await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != memberID, ct))
                return false;
            if(await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != memberID, ct))
                return false;

            _mapper.Map(model, member);
            var result = await _memberRepository.UpdateAsync(ct);
            return result > 0;
        }
    }
}
