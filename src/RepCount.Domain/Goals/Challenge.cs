using RepCount.Domain.Common;

namespace RepCount.Domain.Goals
{
    public class Challenge : Entity 
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public bool IsActive { get; private set; }

        private Challenge()
        {
        }

        public Challenge(string name, string description, DateOnly startDate, DateOnly endDate)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Challenge name is required.");

            if (endDate < startDate)
                throw new ArgumentException("Challenge end date cannot precede its start date.");

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            StartDate = startDate;
            EndDate = endDate;
            IsActive = true; // Challenges are active by default 
        }
    }
}
