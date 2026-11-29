using RepCount.Domain.Common;
namespace RepCount.Domain.Goals
{
    public class FitnessGoal : Entity
    {
        public Guid UserProfileId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public GoalType GoalType { get; private set; }
        public decimal TargetValue { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public GoalStatus Status { get; private set; }
        private readonly List<GoalProgress> _progressEntries = [];
        public IReadOnlyCollection<GoalProgress> ProgressEntries =>
            _progressEntries.AsReadOnly();

        private FitnessGoal()
        {
            Name = string.Empty;
        }

        public FitnessGoal(
        Guid userProfileId,
        string name,
        GoalType goalType,
        decimal targetValue,
        DateOnly startDate,
        DateOnly endDate)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
            Name = ValidateName(name);
            GoalType = ValidateGoalType(goalType);

            if (targetValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(targetValue));

            if (endDate < startDate)
                throw new ArgumentException("End date cannot be before start date.");

            TargetValue = targetValue;
            StartDate = startDate;
            EndDate = endDate;
            Status = GoalStatus.NotStarted;
        }

        public void Activate()
        {
            if (Status != GoalStatus.NotStarted && Status != GoalStatus.Paused)
                throw new InvalidOperationException("This goal cannot be activated.");

            Status = GoalStatus.Active;
        }

        public void Pause()
        {
            if (Status != GoalStatus.Active)
                throw new InvalidOperationException("Only active goals can be paused.");

            Status = GoalStatus.Paused;
        }

        public void Cancel()
        {
            if (Status == GoalStatus.Completed || Status == GoalStatus.Cancelled)
                throw new InvalidOperationException("This goal cannot be cancelled.");

            Status = GoalStatus.Cancelled;
        }

        public void RecordProgress(decimal currentValue, DateTimeOffset recordedAt)
        {
            if (Status != GoalStatus.Active)
                throw new InvalidOperationException("Progress can only be recorded for active goals.");

            if (currentValue < 0)
                throw new ArgumentOutOfRangeException(nameof(currentValue));

            _progressEntries.Add(new GoalProgress(Id, currentValue, recordedAt));

            if (currentValue >= TargetValue)
                Status = GoalStatus.Completed;
        }

        private static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Goal name is required.");

            return name.Trim();
        }

        private static GoalType ValidateGoalType(GoalType goalType)
        {
            if (!Enum.IsDefined(goalType))
                throw new ArgumentOutOfRangeException(nameof(goalType));

            return goalType;
        }
    }
}
