using RepCount.Domain.Common;

namespace RepCount.Domain.Users
{
    public class ActivityPreference : Entity
    {
        public Guid UserProfileId { get; private set; }
        public List<string> PreferredActivityTypes { get; private set; } = [];

        private ActivityPreference()
        {
        }

        public ActivityPreference(Guid userProfileId)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
        }

        public void SetPreferredActivityTypes(IEnumerable<string> activityTypes)
        {
            ArgumentNullException.ThrowIfNull(activityTypes);

            var types = activityTypes
                .Where(type => !string.IsNullOrWhiteSpace(type))
                .Select(type => type.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            PreferredActivityTypes = types;
        }
    }
}
