using RepCount.Domain.Common;

namespace RepCount.Domain.Motivation
{
    public class Achievement: Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public AchievementType Type { get; private set; }
        public int RequiredValue { get; private set; }
        public bool IsActive { get; private set; }

        private Achievement()
        {
            Name = string.Empty;
            Description = string.Empty;
        }

        public Achievement(
            string name,
            string? description,
            AchievementType type,
            int requiredValue)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Achievement name is required.");

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type));

            if (requiredValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(requiredValue));

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            Type = type;
            RequiredValue = requiredValue;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
