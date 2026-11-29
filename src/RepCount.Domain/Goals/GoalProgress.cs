using RepCount.Domain.Common;

namespace RepCount.Domain.Goals
{
    public class GoalProgress : Entity
    {
        public Guid FitnessGoalId { get; private set; }
        public decimal CurrentValue { get; private set; }
        public DateTimeOffset RecordedAt { get; private set; }

        private GoalProgress()
        {
        }

        public GoalProgress(Guid fitnessGoalId, decimal currentValue, DateTimeOffset recordedAt)
        {
            if (fitnessGoalId == Guid.Empty)
                throw new ArgumentException("Fitness goal ID is required.");
            if (currentValue < 0)
                throw new ArgumentOutOfRangeException(nameof(currentValue), "Current value cannot be negative.");

            FitnessGoalId = fitnessGoalId;
            CurrentValue = currentValue;
            RecordedAt = recordedAt;
        }
    }
}
