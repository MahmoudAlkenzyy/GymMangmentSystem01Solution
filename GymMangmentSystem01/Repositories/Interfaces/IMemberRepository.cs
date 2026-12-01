using GymMangmentSystem01.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAysnc ( CancellationToken ct = default );
        Task<Member?> FirstOrDefaultAsync ( Expression<Func<Member , bool>> predicate , bool tracking = false , CancellationToken ct = default );
        Task<Member?> GetMemberWithCurrewntOrUpcomingMembershipAsync ( int memberId , DateTime now , CancellationToken ct = default );
    }
}
