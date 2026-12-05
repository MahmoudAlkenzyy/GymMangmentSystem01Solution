using AutoMapper;
using AutoMapper.Execution;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Members;

namespace GymMangmentSystem01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService ( IMemberRepository memberRepository , IMapper mapper , IMembershipRepository membershipRepository )
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync ( CreateMemberViewModel model , CancellationToken cn = default )
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime ( DateTime.Now ).AddYears ( -16 );
            if ( !IsOldEnough )
                return false;
            if ( await _memberRepository.AnyAsync ( m => m.Email == model.Email , cn ) )
                return false;
            if ( await _memberRepository.AnyAsync ( m => m.Phone == model.Phone , cn ) )
                return false;

            var member = _mapper.Map<Entities.Member> ( model );
            var result = await _memberRepository.AddAsync ( member , cn )> 0;
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync ( CancellationToken cn = default )
        {
            var members =await _memberRepository.GetAllAsync ( cn );
            var memberViewModels =_mapper.Map<IEnumerable<MemberViewModel>> ( members );
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync ( int memberId , CancellationToken cn = default )
        {
            var now = DateTime.UtcNow;
            var member =await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync ( memberId,now , cn );
            if ( member == null )
                return null;

            var ViewModel =_mapper.Map<MemberDetailsViewModel> ( member );
            var membership = member.MemberShips.FirstOrDefault();
            if ( membership != null )
                ViewModel.MembershipStatus = membership.Status;

            return ViewModel;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync ( int memberId , CancellationToken cn = default )
        {
            var member = await _memberRepository.FirstOrDefaultAsync ( m => m.Id == memberId , ct :cn);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel> ( member );
        }

        public async Task<bool> RemoveMemberAsync ( int id , CancellationToken cn = default )
        {
            var member = await _memberRepository.FirstOrDefaultAsync ( m => m.Id == id ,tracking:true, ct :cn);
            if ( member is null )
                return false;
            var now = DateTime.Now;
            if ( await _membershipRepository.AnyAsync ( m => m.MemberId == member.Id && m.StartDate <= now && m.EndDate >= now , cn ) )
                return false;
            return await _memberRepository.DeleteAsync ( member , cn ) > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync ( int id , UpdateMemberViewModel model , CancellationToken cn = default )
        {
            var member = await _memberRepository.FirstOrDefaultAsync ( m => m.Id == id ,tracking:true, ct :cn);
            if ( member is null )
                return false;
            if ( await _memberRepository.AnyAsync ( m => m.Email == model.Email && m.Id != id , cn ) )
                return false;
            if ( await _memberRepository.AnyAsync ( m => m.Phone == model.Phone && m.Id != id , cn ) )
                return false;

            _mapper.Map ( model , member );
            var result = await _memberRepository.UpdateAsync ( ct :cn);
            return result > 0;
        }
    }
}
