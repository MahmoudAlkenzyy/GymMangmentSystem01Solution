using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Members;

namespace GymMangmentSystem01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly MemberRepository _memberRepository;

        public MemberService ( MemberRepository memberRepository )
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync ( CancellationToken cn = default )
        {
            var members =await _memberRepository.GetAllAysnc ( cn );
            var memberViewModels = members.Select ( m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone
            } ).ToList ( );
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync ( int memberId , CancellationToken cn = default )
        {
            throw new NotImplementedException ( );
        }
    }
}
