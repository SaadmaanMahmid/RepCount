using RepCount.Domain.Common;

namespace RepCount.Domain.Users
{
    public class AccessibilityPreference : Entity
    {
        public Guid UserProfileId { get; private set; }
        public bool PreferLowImpactActivities { get; private set; }
        public bool PreferSeatedActivities { get; private set; }
        public bool EnableSimplifiedInstructions { get; private set; }

        private AccessibilityPreference()
        {
        }

        public AccessibilityPreference(Guid userProfileId)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
        }

        public void UpdatePreferences(bool preferLowImpactActivities,
            bool preferSeatedActivities,
            bool enableSimplifiedInstructions)
        {
            PreferLowImpactActivities = preferLowImpactActivities;
            PreferSeatedActivities = preferSeatedActivities;
            EnableSimplifiedInstructions = enableSimplifiedInstructions;
        }
    }

}
