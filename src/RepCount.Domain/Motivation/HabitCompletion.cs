using RepCount.Domain.Common;

namespace RepCount.Domain.Motivation
{
    public class HabitCompletion : Entity
    {
        public Guid HabitId { get; private set; }

        public DateOnly CompletedOn { get; private set; }

        private HabitCompletion()
        {
        }

        internal HabitCompletion(Guid habitId, DateOnly completedOn)
        {
            if (habitId == Guid.Empty)
                throw new ArgumentException("Habit ID is required.");

            HabitId = habitId;
            CompletedOn = completedOn;
        }
    }
}
