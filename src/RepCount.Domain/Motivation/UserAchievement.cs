using RepCount.Domain.Common;

namespace RepCount.Domain.Motivation
{
    public class UserAchievement : Entity
    {
        public Guid UserProfileId { get; private set; }
        public Guid AchievementId { get; private set; }
        public DateTimeOffset EarnedAt { get; private set; }

        private UserAchievement()
        {
        }

        public UserAchievement(Guid userProfileId, Guid achievementId)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (achievementId == Guid.Empty)
                throw new ArgumentException("Achievement ID is required.");

            UserProfileId = userProfileId;
            AchievementId = achievementId;
            EarnedAt = DateTimeOffset.UtcNow;
        }
    }
}
