using RepCount.Domain.Exercises;
using RepCount.Domain.Workouts;
using Xunit;

namespace RepCount.Domain.Tests
{
    public class WorkoutSessionTests
    {
        [Fact]
        public void CreateSession_ShouldStartAsInProgress()
        {
            // Arrange & Act
            var session = new WorkoutSession(Guid.NewGuid());

            // Assert
            Assert.Equal(WorkoutSessionStatus.InProgress, session.Status);
            Assert.Null(session.CompletedAt);
        }

        [Fact]
        public void AddExercise_ToInProgressSession_ShouldSucceed()
        {
            // Arrange
            var session = new WorkoutSession(Guid.NewGuid());

            // Act
            session.AddExercise(
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            // Assert
            Assert.Single(session.Exercises);
        }

        [Fact]
        public void CompleteSession_WithoutExercises_ShouldThrowException()
        {
            // Arrange
            var session = new WorkoutSession(Guid.NewGuid());

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                session.Complete());
        }

        [Fact]
        public void CompleteSession_WithExercises_ShouldSucceed()
        {
            // Arrange
            var session = new WorkoutSession(Guid.NewGuid());

            session.AddExercise(
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            // Act
            session.Complete();

            // Assert
            Assert.Equal(WorkoutSessionStatus.Completed, session.Status);
            Assert.NotNull(session.CompletedAt);
        }

        [Fact]
        public void AddExercise_ToCompletedSession_ShouldThrowException()
        {
            // Arrange
            var session = new WorkoutSession(Guid.NewGuid());

            session.AddExercise(
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            session.Complete();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                session.AddExercise(
                    Guid.NewGuid(),
                    2,
                    ExerciseMeasurement.Duration));
        }

        [Fact]
        public void CancelCompletedSession_ShouldThrowException()
        {
            // Arrange
            var session = new WorkoutSession(Guid.NewGuid());

            session.AddExercise(
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            session.Complete();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                session.Cancel());
        }
    }
}
