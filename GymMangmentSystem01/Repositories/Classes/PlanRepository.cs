using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {

        private GymDbContext _DbContext;
        public PlanRepository ( GymDbContext dbContext )
        {
            _DbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync ( Expression<Func<Plan , bool>> predicate = null , CancellationToken cn = default )
        {
            IQueryable<Plan> query = _DbContext.Plans;
            if ( predicate != null )
            {
                query = query.Where ( predicate );
            }
            return await query.ToListAsync ( cn );
        }

        public async Task<Plan?> GetPlanByIdAsync ( int id , CancellationToken ct = default )
        {
            return await _DbContext.Plans.FindAsync ( [id] , cancellationToken: ct );
        }

        public async Task<int> UpdateAsync ( CancellationToken ct = default )
        {
            try
            {
                return await _DbContext.SaveChangesAsync ( ct );
            }
            catch ( Exception ex )
            {
                Console.WriteLine ( ex );
                return 0;
            }
        }
    }
}
