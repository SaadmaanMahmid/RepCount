using RepCount.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepCount.Application.Users
{
    public sealed class CreateUserProfile(IUserProfileRepository profiles)
    {
        /// <summary>
        /// Creates a profile for the supplied authenticated identity.
        /// Returns null when that identity already has a profile.
        /// </summary>
        public async Task<UserProfileDTO?> ExecuteAsync(
        string identityUserId,
        string displayName,
        FitnessFocus fitnessFocus,
        CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var profile = new UserProfile(identityUserId, displayName, fitnessFocus);

            if (!await profiles.TryAddAsync(profile, cancellationToken))
                return null;

            return new UserProfileDTO(
                profile.Id,
                profile.DisplayName,
                profile.FitnessFocus);
        }
    }
}
