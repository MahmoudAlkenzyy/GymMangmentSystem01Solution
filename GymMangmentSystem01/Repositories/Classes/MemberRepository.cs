using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository ( GymDbContext dbContext ) : base ( dbContext )
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync ( int memberId , DateTime now , CancellationToken ct = default )
        {
            return await _dbContext.Members.AsNoTracking ( )
                .Include ( m => m.MemberShips.Where ( ms => ms.EndDate >= now ).OrderBy ( ms => ms.StartDate ).Take ( 1 ) ).ThenInclude ( mp => mp.Plan )
                .FirstOrDefaultAsync ( m => m.Id == memberId , ct );
        }



        private async Task<int> SaveAsync ( CancellationToken ct = default )
        {
            try
            {
                return await _dbContext.SaveChangesAsync ( ct );
            }
            catch ( DbException ex )
            {
                Console.WriteLine ( ex );
                return 0;
            }
        }

    }
}
