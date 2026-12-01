using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Repositories.Interfaces;

namespace GymMangmentSystem01.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository ( GymDbContext dbContext )
        {
            _dbContext = dbContext;
        }

    }
}
