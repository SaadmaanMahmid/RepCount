using RepCount.Domain.Common;

namespace RepCount.Domain.Notifications
{
    public class Reminder : Entity
    {
        public Guid UserProfileId { get; private set; }
        public ReminderType Type { get; private set; }
        public TimeOnly ScheduledTime { get; private set; }
        public bool IsEnabled { get; private set; }
        public string? Description { get; private set; }

        private Reminder()
        {
        }

        public Reminder(
            Guid userProfileId,
            ReminderType type,
            TimeOnly scheduledTime,
            string? description = null)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type));

            UserProfileId = userProfileId;
            Type = type;
            ScheduledTime = scheduledTime;
            Description = description?.Trim();
            IsEnabled = true;
        }

        public void UpdateSchedule(
            TimeOnly scheduledTime,
            string? description)
        {
            ScheduledTime = scheduledTime;
            Description = description?.Trim();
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
