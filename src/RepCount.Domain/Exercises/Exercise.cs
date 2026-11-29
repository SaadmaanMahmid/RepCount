using RepCount.Domain.Common;
namespace RepCount.Domain.Exercises
{
    public class Exercise : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public ExerciseCategory Category { get; private set; }
        public string Equipment { get; private set; } = string.Empty;
        public ExerciseMeasurement Measurements { get; private set; }


        private Exercise()
        {
        }
        public Exercise(string name,
        ExerciseCategory category,
        ExerciseMeasurement measurements,
        string description = "",
        string equipment = "")
        {
            UpdateDetails(name, description, measurements, category, equipment);
        }
        private void UpdateDetails(string name, string description, ExerciseMeasurement measurements, ExerciseCategory category, string? equipment = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Exercise name is required.");
            if (!Enum.IsDefined(category))
                throw new ArgumentOutOfRangeException(nameof(category), "A valid exercise category must be selected.");
            if (measurements == ExerciseMeasurement.None ||
            (measurements & ~(ExerciseMeasurement.Repetitions |
                              ExerciseMeasurement.Weight |
                              ExerciseMeasurement.Duration |
                              ExerciseMeasurement.Distance)) != 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(measurements), "At least one valid measurement must be selected.");
            }

            Name = name.Trim();
            Category = category;
            Measurements = measurements;
            Description = description?.Trim() ?? string.Empty;
            Equipment = equipment?.Trim() ?? string.Empty;
        }
    }
}
