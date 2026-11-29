using RepCount.Domain.Common;

namespace RepCount.Domain.Activities
{
    public class ActivityRecord : Entity
    {
        public Guid UserProfileId { get; private set; }
        public Guid ActivityTypeId { get; private set; }
        public DateTimeOffset StartedAt { get; private set; }
        public int DurationMinutes { get; private set; }
        public string Notes { get; private set; } = string.Empty;

        private ActivityRecord()
        {
        }

        public ActivityRecord(Guid userProfileId, Guid activityTypeId, DateTimeOffset startedAt, int durationMinutes, string notes)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");
            if (activityTypeId == Guid.Empty)
                throw new ArgumentException("Activity type ID is required.");
            if (durationMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Activity duration must be greater than zero.");
            UserProfileId = userProfileId;
            ActivityTypeId = activityTypeId;
            StartedAt = startedAt;
            DurationMinutes = durationMinutes;
            Notes = notes?.Trim() ?? string.Empty;
        }

        public void updateNotes(string notes)
        {
            Notes = notes?.Trim() ?? string.Empty;
        }
    }
}
