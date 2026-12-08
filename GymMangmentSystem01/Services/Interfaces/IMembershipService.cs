using GymMangmentSystem01.ViewModels.Members;
using GymMangmentSystem01.ViewModels.Memberships;
using GymMangmentSystem01.ViewModels.Plans;
using System.Collections;

namespace GymMangmentSystem01.Services.Interfaces
{
    public interface IMemberShipService
    {
        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync ( CancellationToken ct = default );
        public Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync ( CancellationToken ct = default );
        public Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync ( CancellationToken ct = default );

        public Task<bool> CreateMembershipsAsync ( CreateMembershipViewModel model , CancellationToken ct = default );

        public Task<bool> CancleMembershipAsync ( int membershipId , CancellationToken ct = default );
    }
}
