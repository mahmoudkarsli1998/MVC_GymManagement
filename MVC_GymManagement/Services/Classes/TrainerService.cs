using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Trainers;

namespace MVC_GymManagement.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(IGenericRepository<Trainer> trainerRepository, ISessionRepository sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers.OrderBy(t => t.Name));
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
                return false;

            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;

            // Trainers with any sessions on record (past or upcoming) can't be deleted
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
