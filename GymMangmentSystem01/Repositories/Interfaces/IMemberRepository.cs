using GymMangmentSystem01.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync ( int memberId , DateTime now , CancellationToken ct = default );

    }
}
