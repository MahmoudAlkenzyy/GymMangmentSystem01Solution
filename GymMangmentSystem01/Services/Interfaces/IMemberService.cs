using GymMangmentSystem01.ViewModels.Members;

namespace GymMangmentSystem01.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync ( CancellationToken cn = default );
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync ( int memberId , CancellationToken cn = default );
    }
}
