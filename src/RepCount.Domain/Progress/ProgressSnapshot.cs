using RepCount.Domain.Common;

namespace RepCount.Domain.Progress
{
    public class ProgressSnapshot : Entity
    {
        public Guid UserProfileId { get; private set; }
        public ProgressPeriod Period { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public int TotalActivities { get; private set; }
        public int TotalWorkouts { get; private set; }
        public int TotalDurationMinutes { get; private set; }

        private ProgressSnapshot()
        {
        }

        public ProgressSnapshot(
            Guid userProfileId,
            ProgressPeriod period,
            DateOnly startDate,
            DateOnly endDate,
            int totalActivities,
            int totalWorkouts,
            int totalDurationMinutes)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (!Enum.IsDefined(period))
                throw new ArgumentOutOfRangeException(nameof(period));

            if (endDate < startDate)
                throw new ArgumentException("End date cannot precede start date.");

            if (totalActivities < 0 || totalWorkouts < 0 || totalDurationMinutes < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(totalActivities),
                    "Progress totals cannot be negative.");

            UserProfileId = userProfileId;
            Period = period;
            StartDate = startDate;
            EndDate = endDate;
            TotalActivities = totalActivities;
            TotalWorkouts = totalWorkouts;
            TotalDurationMinutes = totalDurationMinutes;
        }
    }
}
