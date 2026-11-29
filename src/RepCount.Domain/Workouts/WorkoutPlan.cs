using RepCount.Domain.Common;
using RepCount.Domain.Exercises;
using RepCount.Domain.Users;

namespace RepCount.Domain.Workouts
{
    public class WorkoutPlan : Entity
    {
        public Guid UserProfileId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        private readonly List<WorkoutPlanExercise> _exercises = [];
        public IReadOnlyCollection<WorkoutPlanExercise> Exercises => _exercises.AsReadOnly();

        private WorkoutPlan()
        {
        }

        public WorkoutPlan(Guid userProfileId, string name, string? description = null)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
            Name = ValidateName(name);
            Description = description?.Trim() ?? string.Empty;
        }

        public void UpdateDetails(string name, string? description)
        {
            Name = ValidateName(name);
            Description = description?.Trim() ?? string.Empty;
        }

        public void AddExercise(Guid exerciseId, int sequence, ExerciseMeasurement measurements)
        {
            if (exerciseId == Guid.Empty)
                throw new ArgumentException("Exercise ID is required.");

            if (sequence <= 0)
                throw new ArgumentOutOfRangeException(nameof(sequence));

            if (measurements == ExerciseMeasurement.None ||
            (measurements & ~(ExerciseMeasurement.Repetitions |
                              ExerciseMeasurement.Weight |
                              ExerciseMeasurement.Duration |
                              ExerciseMeasurement.Distance)) != 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(measurements), "At least one valid measurement must be selected.");
            }

            if (_exercises.Any(x => x.Sequence == sequence))
                throw new InvalidOperationException(
                    "Exercise sequence already exists in this workout plan.");

            _exercises.Add(new WorkoutPlanExercise(Id, exerciseId, sequence, measurements));
        }

        public void RemoveExercise(Guid exerciseId)
        {
            var exercise = _exercises.FirstOrDefault(x => x.ExerciseId == exerciseId);

            if (exercise is not null)
                _exercises.Remove(exercise);
        }

        private static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Workout plan name is required.");

            return name.Trim();
        }

    }
}
