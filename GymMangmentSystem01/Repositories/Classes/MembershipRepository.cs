using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly  GymDbContext _dbContext;
        public MembershipRepository ( GymDbContext dbContext ) : base ( dbContext )
        {
            _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync ( Expression<Func<MemberShip , bool>>? predicate = null , CancellationToken ct = default )
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking ( )
                .Include ( ms => ms.Member )
                .Include ( ms => ms.Plan );
            if ( predicate != null )
            {
                query = query.Where ( predicate );
            }
            return await query.OrderBy ( ms => ms.StartDate ).ToListAsync ( ct );
        }

        public async Task<DateTime?> GetLatestEndDateAsync ( int memberId , DateTime now , CancellationToken ct = default )
        {
            return await _dbContext.MemberShips.Where ( ms => ms.MemberId == memberId && ms.EndDate >= now ).MaxAsync ( ms => ( DateTime? ) ms.EndDate , ct );
        }
    }
}
