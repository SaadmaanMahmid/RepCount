using RepCount.Domain.Common;

namespace RepCount.Domain.Motivation
{
    public class Habit : Entity
    {
        public Guid UserProfileId { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public HabitFrequency Frequency { get; private set; }

        public bool IsActive { get; private set; }

        private readonly List<HabitCompletion> _completions = [];

        public IReadOnlyCollection<HabitCompletion> Completions =>
            _completions.AsReadOnly();

        private Habit()
        {
            Name = string.Empty;
            Description = string.Empty;
        }

        public Habit(
            Guid userProfileId,
            string name,
            string? description,
            HabitFrequency frequency)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
            UpdateDetails(name, description, frequency);
            IsActive = true;
        }

        public void UpdateDetails(
            string name,
            string? description,
            HabitFrequency frequency)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Habit name is required.");

            if (!Enum.IsDefined(frequency))
                throw new ArgumentOutOfRangeException(nameof(frequency));

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            Frequency = frequency;
        }

        public void Complete(DateOnly completedOn)
        {
            if (!IsActive)
                throw new InvalidOperationException("Inactive habits cannot be completed.");

            if (_completions.Any(x => x.CompletedOn == completedOn))
                throw new InvalidOperationException("Habit already completed on this date.");

            _completions.Add(new HabitCompletion(Id, completedOn));
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
