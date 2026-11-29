using RepCount.Domain.Common;

namespace RepCount.Domain.Notifications
{
    public class Notification : Entity
    {
        public Guid UserProfileId { get; private set; }

        public string Title { get; private set; }

        public string Message { get; private set; }

        public NotificationType Type { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? ReadAt { get; private set; }

        public bool IsRead => ReadAt.HasValue;

        private Notification()
        {
            Title = string.Empty;
            Message = string.Empty;
        }

        public Notification(
            Guid userProfileId,
            string title,
            string message,
            NotificationType type)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Notification title is required.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Notification message is required.");

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type));

            UserProfileId = userProfileId;
            Title = title.Trim();
            Message = message.Trim();
            Type = type;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public void MarkAsRead()
        {
            ReadAt ??= DateTimeOffset.UtcNow;
        }
    }
}
