using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Services.Interfaces;

namespace GymMangmentSystem01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly MemberRepository _memberRepository;

        public MemberService ( MemberRepository memberRepository )
        {
            _memberRepository = memberRepository;
        }
    }
}
