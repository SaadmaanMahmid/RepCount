using RepCount.Domain.Common;

namespace RepCount.Domain.Motivation
{
    public class WorkoutStreak : Entity
    {
        public Guid UserProfileId { get; private set; }
        public int CurrentCount { get; private set; }
        public int LongestCount { get; private set; }
        public DateOnly? LastActivityDate { get; private set; }

        private WorkoutStreak()
        {
        }

        public WorkoutStreak(Guid userProfileId)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
        }

        public void RecordQualifyingActivity(DateOnly activityDate)
        {
            if (LastActivityDate.HasValue)
            {
                if (activityDate < LastActivityDate.Value)
                    throw new InvalidOperationException(
                        "Activity dates must be recorded chronologically.");

                if (activityDate == LastActivityDate.Value)
                    return;

                CurrentCount = activityDate.DayNumber - LastActivityDate.Value.DayNumber == 1
                    ? CurrentCount + 1
                    : 1;
            }
            else
            {
                CurrentCount = 1;
            }

            LastActivityDate = activityDate;

            if (CurrentCount > LongestCount)
                LongestCount = CurrentCount;
        }
    }
}
