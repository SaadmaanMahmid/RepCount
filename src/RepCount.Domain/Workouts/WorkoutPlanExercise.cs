
using RepCount.Domain.Common;
using RepCount.Domain.Exercises;

namespace RepCount.Domain.Workouts
{
    public class WorkoutPlanExercise : Entity
    {
        public Guid WorkoutPlanId { get; private set; }
        public Guid ExerciseId { get; private set; }
        public int Sequence { get; private set; }
        public ExerciseMeasurement Measurements { get; private set; }

        private WorkoutPlanExercise()
        {
        }

        internal WorkoutPlanExercise(Guid workoutPlanId, Guid exerciseId, int sequence, ExerciseMeasurement measurements)
        {
            if (workoutPlanId == Guid.Empty)
                throw new ArgumentException("Workout plan ID is required.");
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

            WorkoutPlanId = workoutPlanId;
            ExerciseId = exerciseId;
            Sequence = sequence;
            Measurements = measurements;
        }
    }
}


