using AutoMapper;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.ViewModels.Members;

namespace GymMangmentSystem01.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile ( )
        {
            MapMember ( );
        }

        private void MapMember ( )
        {
            CreateMap<Member , MemberViewModel> ( )
                .ForMember ( dest => dest.Gender , opt => opt.MapFrom ( src => src.Gender.ToString ( ) ) );
            CreateMap<Member , MemberDetailsViewModel> ( )
                .ForMember ( dest => dest.Address , opt => opt.MapFrom ( src => $"{src.Address.BuildingNumber}, {src.Address.Street}, {src.Address.City}" ) )
                .ForMember ( dest => dest.PlanName , opt => opt.MapFrom ( src => src.MemberShips.Select ( ms => ms.Plan.Name ).FirstOrDefault ( ) ) )
                .ForMember ( dest => dest.MembershipStartDate , opt => opt.MapFrom ( src => src.MemberShips.Any ( ) ? src.MemberShips.First ( ).StartDate.ToShortDateString ( ) : null ) )
                .ForMember ( dest => dest.MembershipEndDate , opt => opt.MapFrom ( src => src.MemberShips.Any ( ) ? src.MemberShips.First ( ).EndDate.ToShortDateString ( ) : null ) )
                .ForMember ( dest => dest.MembershipStatus , opt => opt.Ignore ( ) );


        }
    }
}
