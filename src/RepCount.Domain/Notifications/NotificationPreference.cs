using RepCount.Domain.Common;

namespace RepCount.Domain.Notifications
{
    public class NotificationPreference : Entity
    {
        public Guid UserProfileId { get; private set; }
        public NotificationType Type { get; private set; }
        public bool IsEnabled { get; private set; }

        private NotificationPreference()
        {
        }

        public NotificationPreference(
            Guid userProfileId,
            NotificationType type,
            bool isEnabled = true)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type));

            UserProfileId = userProfileId;
            Type = type;
            IsEnabled = isEnabled;
        }

        public void Enable()
        {
            IsEnabled = true;
        }

        public void Disable()
        {
            IsEnabled = false;
        }
    }
}
