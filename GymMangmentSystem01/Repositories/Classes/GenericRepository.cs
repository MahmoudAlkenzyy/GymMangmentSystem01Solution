using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> _set;

        //protected readonly

        public GenericRepository ( GymDbContext dbContext )
        {
            _dbContext = dbContext;
            _set = dbContext.Set<TEntity> ( );
        }
        public async Task<int> AddAsync ( TEntity entity , CancellationToken ct = default )
        {
            _set.Add ( entity );
            return await SaveAsync ( ct );
        }

        public Task<bool> AnyAsync ( Expression<Func<TEntity , bool>> predicate , CancellationToken ct = default )
        {
            return _set.AnyAsync ( ct );
        }

        public async Task<int> CountAsync ( Expression<Func<TEntity , bool>>? predicate = null , CancellationToken ct = default )
      => predicate == null ? await _set.CountAsync ( ct ) : await _set.CountAsync ( predicate , ct );

        public async Task<int> DeleteAsync ( TEntity entity , CancellationToken ct = default )
        {
            _set.Remove ( entity );
            return await SaveAsync ( ct );
        }

        public async Task<TEntity?> FirstOrDefaultAsync ( Expression<Func<TEntity , bool>> predicate , bool tracking = false , CancellationToken ct = default )
        {
            IQueryable<TEntity>query = tracking? _set: _set.AsNoTracking();
            return await query.FirstOrDefaultAsync ( predicate , ct );

        }

        public async Task<IEnumerable<TEntity>> GetAllAsync ( CancellationToken ct = default )
        {
            IQueryable<TEntity> query = _set.AsNoTracking();
            return await query.ToListAsync ( ct );
        }


        public async Task<int> UpdateAsync ( CancellationToken ct = default )
        {
            return await SaveAsync ( ct );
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
