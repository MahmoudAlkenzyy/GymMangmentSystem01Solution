using GymMangmentSystem01.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        public Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync ( Expression<Func<MemberShip , bool>>? predicate = null , CancellationToken ct = default );
        public Task<DateTime?> GetLatestEndDateAsync ( int memberId , DateTime now , CancellationToken ct = default );

    }
}
