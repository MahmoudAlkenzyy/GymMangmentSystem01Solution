using AutoMapper;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.ViewModels.Members;
using GymMangmentSystem01.ViewModels.Memberships;
using GymMangmentSystem01.ViewModels.Plans;

namespace GymMangmentSystem01.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile ( )
        {
            MapMember ( );
            MapMemberShips ( );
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

            CreateMap<CreateMemberViewModel , Member> ( )
                .ForMember ( dest => dest.Address , opt => opt.MapFrom ( src => new Address
                {
                    BuildingNumber = src.BuildingNumber ,
                    Street = src.Street ,
                    City = src.City
                } ) );
            CreateMap<Member , UpdateMemberViewModel> ( )
                .ForMember ( dest => dest.BuildingNumber , opt => opt.MapFrom ( src => src.Address.BuildingNumber ) )
                .ForMember ( dest => dest.Street , opt => opt.MapFrom ( src => src.Address.Street ) )
                .ForMember ( dest => dest.City , opt => opt.MapFrom ( src => src.Address.City ) );

            CreateMap<UpdateMemberViewModel , Member> ( )
                .ForMember ( dest => dest.Name , opt => opt.Ignore ( ) ).
                AfterMap ( ( src , dest ) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                } );

        }

        public void MapMemberShips ( )
        {
            CreateMap<MemberShip , MembershipViewModel> ( )
    .ForMember ( dest => dest.MemberName , opt => opt.MapFrom ( src => src.Member.Name ) )
    .ForMember ( dest => dest.PlanName , opt => opt.MapFrom ( src => src.Plan.Name ) );

            CreateMap<Member , MemberSelectListViewModel> ( );
            CreateMap<Plan , PlanSelectListViewModel> ( );

        }

    }
}
