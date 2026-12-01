using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository ( GymDbContext dbContext )
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> FirstOrDefaultAsync ( Expression<Func<Member , bool>> predicate , bool tracking = false , CancellationToken ct = default )
        {
            IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync ( predicate , ct );
        }

        public async Task<IEnumerable<Member>> GetAllAysnc ( CancellationToken ct = default )
        {
            var members = await _dbContext.Members.AsNoTracking().ToListAsync( ct );
            throw new NotImplementedException ( );
        }

        public async Task<Member?> GetMemberWithCurrewntOrUpcomingMembershipAsync ( int memberId , DateTime now , CancellationToken ct = default )
        {
            return await _dbContext.Members.AsNoTracking ( )
                .Include ( m => m.MemberShips.Where ( ms => ms.StartDate <= now && ms.EndDate >= now ).OrderBy ( ms => ms.StartDate ).Take ( 1 ) ).ThenInclude ( mp => mp.Plan )
                .FirstOrDefaultAsync ( m => m.Id == memberId , ct );
        }
    }
}
