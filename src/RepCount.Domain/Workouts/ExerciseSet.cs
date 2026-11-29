using RepCount.Domain.Common;

namespace RepCount.Domain.Workouts
{
    public class ExerciseSet : Entity
    {
        public Guid WorkoutExerciseId { get; private set; }
        public int SetNumber { get; private set; }
        public int? Repetitions { get; private set; }
        public decimal? Weight { get; private set; }
        public int? DurationSeconds { get; private set; }
        public decimal? Distance { get; private set; }

        private ExerciseSet()
        {
        }
        internal ExerciseSet(Guid workoutExerciseId, int setNumber, int? repetitions, decimal? weight, int? durationSeconds, decimal? distance = null)
        {
            if (workoutExerciseId == Guid.Empty)
                throw new ArgumentException("Workout exercise ID is required.");
            if (setNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(setNumber));
            if (repetitions <= 0)
                throw new ArgumentOutOfRangeException(nameof(repetitions));
            if (weight < 0)
                throw new ArgumentOutOfRangeException(nameof(weight));
            if (durationSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationSeconds));
            if (distance.HasValue && distance.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(distance));
            if (repetitions is null && weight is null && durationSeconds is null && distance is null)
                throw new ArgumentException("At least one set measurement is required.");

            WorkoutExerciseId = workoutExerciseId;
            SetNumber = setNumber;
            Repetitions = repetitions;
            Weight = weight;
            DurationSeconds = durationSeconds;
            Distance = distance;
        }
    }
}
