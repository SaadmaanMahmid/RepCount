using RepCount.Domain.Common;
using RepCount.Domain.Exercises;

namespace RepCount.Domain.Workouts
{
    public class WorkoutExercise : Entity
    {
        public Guid WorkoutId { get; private set; }
        public Guid ExerciseId { get; private set; }
        public int Sequence { get; private set; }
        public ExerciseMeasurement Measurements { get; private set; }
        private readonly List<ExerciseSet> _sets = [];
        public IReadOnlyCollection<ExerciseSet> Sets => _sets.AsReadOnly();

        private WorkoutExercise()
        {
        }

        internal WorkoutExercise(Guid workoutSessionId, Guid exerciseId, int sequence,ExerciseMeasurement measurements)
        {
            if (workoutSessionId == Guid.Empty)
                throw new ArgumentException("Workout session ID is required.");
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
            WorkoutId = workoutSessionId;
            ExerciseId = exerciseId;
            Sequence = sequence;
            Measurements = measurements;
        }

        public void AddSet(int setNumber, int? repetitions, decimal? weight, int? durationSeconds, decimal? distance = null)
        {
            if (setNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(setNumber));

            if (_sets.Any(x => x.SetNumber == setNumber))
                throw new InvalidOperationException("Set number already exists.");

            if (repetitions.HasValue &&
    !Measurements.HasFlag(ExerciseMeasurement.Repetitions))
                throw new InvalidOperationException("This exercise does not support repetitions.");

            if (weight.HasValue &&
                !Measurements.HasFlag(ExerciseMeasurement.Weight))
                throw new InvalidOperationException("This exercise does not support weight.");

            if (durationSeconds.HasValue &&
                !Measurements.HasFlag(ExerciseMeasurement.Duration))
                throw new InvalidOperationException("This exercise does not support duration.");

            if (distance.HasValue &&
                !Measurements.HasFlag(ExerciseMeasurement.Distance))
                throw new InvalidOperationException("This exercise does not support distance.");

            _sets.Add(new ExerciseSet(Id, setNumber, repetitions, weight, durationSeconds, distance));
        }
    }
}
