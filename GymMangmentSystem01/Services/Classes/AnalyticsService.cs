using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels;

namespace GymMangmentSystem01.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _mamberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _SessionRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService ( IGenericRepository<Member> mamberRepository , IGenericRepository<Trainer> trainerRepository , IGenericRepository<Session> SessionRepository ,
            IPlanRepository planRepository
            )
        {
            _mamberRepository = mamberRepository;
            _trainerRepository = trainerRepository;
            _SessionRepository = SessionRepository;
            _planRepository = planRepository;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync ( CancellationToken ct = default )
        {
            var now = DateTime.Now;
            var activePlans = await _planRepository.GetAllAsync ( p => p.IsActive , ct );
            // ... other analytics calculations
            return new AnalyticsViewModel
            {
                TotalMembers = await _mamberRepository.CountAsync ( ct: ct ) ,
                ActiveMembers = await _mamberRepository.CountAsync ( m => m.MemberShips.Any ( s => s.StartDate <= now && s.EndDate >= now ) , ct ) ,
                TotalTrainers = await _trainerRepository.CountAsync ( ct: ct ) ,
                ActivePlans = activePlans.Count ( ) ,
                UpcomingSessions = await _SessionRepository.CountAsync ( s => s.StartTime > now , ct ) ,
                OngoingSessions = await _SessionRepository.CountAsync ( s => s.StartTime <= now && s.EndTime >= now , ct ) ,
                CompletedSessions = await _SessionRepository.CountAsync ( s => s.EndTime < now , ct ) ,
            };
        }
    }
}
