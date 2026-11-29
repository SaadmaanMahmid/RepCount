using RepCount.Domain.Common;
using RepCount.Domain.Exercises;


namespace RepCount.Domain.Workouts
{
    public class WorkoutSession : Entity
    {
        private readonly List<WorkoutExercise> _exercises = [];
        public Guid UserProfileId { get; private set; }
        public Guid? WorkoutPlanId { get; private set; }
        public DateTimeOffset StartedAt { get; private set; }
        public DateTimeOffset? CompletedAt { get; private set; }
        public WorkoutSessionStatus Status { get; private set; }
        public IReadOnlyCollection<WorkoutExercise> Exercises => _exercises.AsReadOnly();

        private WorkoutSession() { }

        public WorkoutSession(Guid userProfileId, Guid? workoutPlanId = null)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (workoutPlanId == Guid.Empty)
                throw new ArgumentException("Workout plan ID cannot be empty.");

            UserProfileId = userProfileId;
            WorkoutPlanId = workoutPlanId;
            StartedAt = DateTimeOffset.UtcNow;
            Status = WorkoutSessionStatus.InProgress;
        }

        public void AddExercise(
            Guid exerciseId,
            int sequence,
            ExerciseMeasurement measurements)
        {
            if (Status != WorkoutSessionStatus.InProgress)
                throw new InvalidOperationException("Exercises can only be added to an in-progress session.");

            if (exerciseId == Guid.Empty)
                throw new ArgumentException("Exercise ID is required.");

            if (sequence <= 0)
                throw new ArgumentOutOfRangeException(nameof(sequence));

            if (_exercises.Any(x => x.ExerciseId == exerciseId))
                throw new InvalidOperationException("Exercise already exists in this session.");

            if (_exercises.Any(x => x.Sequence == sequence))
                throw new InvalidOperationException("Exercise sequence already exists.");

            var exercise = new WorkoutExercise(
                Id, exerciseId, sequence, measurements);

            _exercises.Add(exercise);
        }

        public void Complete()
        {
            if (Status != WorkoutSessionStatus.InProgress)
                throw new InvalidOperationException("Only in-progress sessions can be completed.");

            if (_exercises.Count == 0)
                throw new InvalidOperationException("A workout session must contain at least one exercise.");

            CompletedAt = DateTimeOffset.UtcNow;
            Status = WorkoutSessionStatus.Completed;
        }

        public void Cancel()
        {
            if (Status != WorkoutSessionStatus.InProgress)
                throw new InvalidOperationException("Only in-progress sessions can be cancelled.");

            Status = WorkoutSessionStatus.Cancelled;
        }
    }
}
