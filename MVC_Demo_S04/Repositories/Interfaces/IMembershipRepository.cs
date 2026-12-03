using MVC_S3.Entites;
using System.Linq.Expressions;

namespace MVC_S3.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}