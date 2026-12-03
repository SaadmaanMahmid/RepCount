using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RepCount.Application.Users;
using RepCount.Domain.Users;

namespace RepCount.Infrastructure.Persistence
{
    public sealed class EfUserProfileRepository(RepCountDbContext dbContext) : IUserProfileRepository
    {
        public async Task<bool> TryAddAsync(UserProfile profile, CancellationToken cancellationToken)
        {
            var entry = dbContext.UserProfiles.Add(profile);

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqlException { Number: 2601 } sql
                      && sql.Message.Contains(
                          $"'{RepCountDbContext.ProfileIdentityIndex}'",
                          StringComparison.Ordinal))
            {
                entry.State = EntityState.Detached;
                return false;
            }
        }
    }   
}
