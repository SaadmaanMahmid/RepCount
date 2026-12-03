using RepCount.Domain.Users;

namespace RepCount.Application.Users
{
    public interface IUserProfileRepository
    {
        /// <summary>
        /// Saves a new profile and returns true. Returns false when identity already has a profile.
        /// The database adapter will later enforce uniqueness during insertion.
        /// </summary>
        Task<bool> TryAddAsync(
            UserProfile profile,
            CancellationToken cancellationToken);
    }
}
