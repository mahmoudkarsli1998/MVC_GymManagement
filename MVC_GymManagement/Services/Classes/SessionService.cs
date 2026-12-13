using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Sessions;
using MVC_GymManagement.ViewModels.Trainers;

namespace MVC_GymManagement.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, IGenericRepository<Trainer> trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers.OrderBy(t => t.Name));
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!await IsValidScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, null, ct))
                return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, ct: ct);

            // Only upcoming sessions can be edited
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);

            // Only upcoming sessions can be edited
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            if (!await IsValidScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, id, ct))
                return false;

            _mapper.Map(model, session);
            session.UpdateddAt = DateTime.Now;

            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null) return false;

            // Only sessions that are not ongoing can be deleted
            var now = DateTime.Now;
            if (session.StartDate <= now && session.EndDate > now)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        // StartDate in the future, EndDate > StartDate, trainer exists,
        // and a trainer can't run two sessions at the same time
        private async Task<bool> IsValidScheduleAsync(int trainerId, DateTime startDate, DateTime endDate, int? sessionId, CancellationToken ct)
        {
            if (startDate <= DateTime.Now)
                return false;

            if (endDate <= startDate)
                return false;

            if (!await _trainerRepository.AnyAsync(t => t.Id == trainerId, ct))
                return false;

            var hasOverlap = await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId
                                                                && s.Id != sessionId
                                                                && s.StartDate < endDate
                                                                && s.EndDate > startDate, ct);
            return !hasOverlap;
        }
    }
}
