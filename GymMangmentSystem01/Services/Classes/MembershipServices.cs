using AutoMapper;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Members;
using GymMangmentSystem01.ViewModels.Memberships;
using GymMangmentSystem01.ViewModels.Plans;

namespace GymMangmentSystem01.Services.Classes
{
    public class MembershipServices : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipServices ( IMembershipRepository membershipRepository , IMapper mapper , IPlanRepository planRepository , IMemberRepository memberRepository )
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<bool> CancleMembershipAsync ( int membershipId , CancellationToken ct = default )
        {
            var now =DateTime.Now;
            var membership =await _membershipRepository.FirstOrDefaultAsync(m=>m.Id == membershipId&&m.EndDate > now,tracking:true,ct:ct);
            if ( membership == null )
                return false;

            int affected;
            if ( membership.StartDate > now )
            {
                affected = await _membershipRepository.DeleteAsync ( membership , ct );
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync ( ct );
            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipsAsync ( CreateMembershipViewModel model , CancellationToken ct = default )
        {
            if ( !await _memberRepository.AnyAsync ( m => m.Id == model.MemberId , ct ) )
                return false;
            var plans = await _planRepository.GetPlanByIdAsync ( model.PlanId , ct );
            if ( plans == null || !plans.IsActive )
                return false;

            var now = DateTime.Now;
            var startDate = model.StartDate??now;
            if ( startDate.Date < now.Date )
                return false;
            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync ( model.MemberId , now , ct );
            if ( latestEndDate.HasValue && latestEndDate.Value.Date > startDate )
                startDate = latestEndDate.Value;

            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays ( plans.DurationDays )
            };
            return await _membershipRepository.AddAsync ( entity , ct ) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync ( CancellationToken ct = default )
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync ( ct: ct );
            return _mapper.Map<IEnumerable<MembershipViewModel>> ( memberships );
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync ( CancellationToken ct = default )
        {
            var now =DateTime.Now;
            var members = await _memberRepository.GetAllAsync ( ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>> ( members );
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync ( CancellationToken ct = default )
        {
            var plans = await _planRepository.GetAllAsync (p=>p.IsActive,ct );
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>> ( plans );
        }
    }
}
