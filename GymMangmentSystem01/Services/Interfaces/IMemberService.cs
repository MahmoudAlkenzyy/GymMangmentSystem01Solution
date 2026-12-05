using GymMangmentSystem01.ViewModels.Members;

namespace GymMangmentSystem01.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync ( CancellationToken cn = default );
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync ( int memberId , CancellationToken cn = default );
        Task<bool> CreateMemberAsync ( CreateMemberViewModel model , CancellationToken cn = default );
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync ( int memberId , CancellationToken cn = default );
        Task<bool> UpdateMemberDetailsAsync ( int id , UpdateMemberViewModel model , CancellationToken cn = default );
        Task<bool> RemoveMemberAsync ( int id , CancellationToken cn = default );
    }
}
