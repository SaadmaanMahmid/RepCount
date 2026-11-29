using RepCount.Domain.Common;

namespace RepCount.Domain.Activities
{
    public class ActivityType : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public ActivityCategory Category { get; private set; }
        private ActivityType()
        {
        }
        public ActivityType(string name, string description, ActivityCategory category)
        {
            UpdateDetails(name, description, category);      
        }

        private void UpdateDetails(string name, string description, ActivityCategory category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Activity type name is required.");
            if (!Enum.IsDefined(category))
                throw new ArgumentOutOfRangeException(nameof(category), "A valid activity category must be selected.");

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            Category = category;
        }
    }
}
