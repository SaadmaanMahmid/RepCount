using RepCount.Domain.Common;

namespace RepCount.Domain.Users
{
    public class ActivityPreference : Entity
    {
        private readonly List<string> _preferredActivityTypes = [];

        public Guid UserProfileId { get; private set; }

        public IReadOnlyCollection<string> PreferredActivityTypes =>
            _preferredActivityTypes.AsReadOnly();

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

            _preferredActivityTypes.Clear();
            _preferredActivityTypes.AddRange(types);
        }
    }
}
