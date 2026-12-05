using AutoMapper;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;

namespace GymMangmentSystem01.Services.Classes
{
    public class MembershipServices : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipServices ( IMembershipRepository membershipRepository , IMapper mapper )
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
    }
}
