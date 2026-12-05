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


    }
}
