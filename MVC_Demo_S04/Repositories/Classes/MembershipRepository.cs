using Microsoft.EntityFrameworkCore;
using MVC_S3.Contexts;
using MVC_S3.Entites;
using MVC_S3.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_S3.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}