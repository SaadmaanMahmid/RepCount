using RepCount.Domain.Exercises;
using RepCount.Domain.Workouts;
using Xunit;

namespace RepCount.Domain.Tests
{
    public class WorkoutExerciseTests
    {
        [Fact]
        public void AddSet_WithValidMeasurements_ShouldSucceed()
        {
            // Arrange
            var workoutExercise = new WorkoutExercise(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions | ExerciseMeasurement.Weight);

            // Act
            workoutExercise.AddSet(1, 10, 50m, null);

            // Assert
            Assert.Single(workoutExercise.Sets);
        }

        [Fact]
        public void AddSet_WithUnsupportedRepetitions_ShouldThrowException()
        {
            // Arrange
            var workoutExercise = new WorkoutExercise(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Duration);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                workoutExercise.AddSet(1, 10, null, null));
        }

        [Fact]
        public void AddSet_WithUnsupportedWeight_ShouldThrowException()
        {
            // Arrange
            var workoutExercise = new WorkoutExercise(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                workoutExercise.AddSet(1, 10, 50m, null));
        }

        [Fact]
        public void AddSet_WithoutMeasurements_ShouldThrowException()
        {
            // Arrange
            var workoutExercise = new WorkoutExercise(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                workoutExercise.AddSet(1, null, null, null));
        }

        [Fact]
        public void AddSet_WithDuplicateSetNumber_ShouldThrowException()
        {
            // Arrange
            var workoutExercise = new WorkoutExercise(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                ExerciseMeasurement.Repetitions);

            workoutExercise.AddSet(1, 10, null, null);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                workoutExercise.AddSet(1, 12, null, null));
        }
    }
}
