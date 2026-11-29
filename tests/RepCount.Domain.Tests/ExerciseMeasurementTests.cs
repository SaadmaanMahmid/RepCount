using RepCount.Domain.Exercises;
using Xunit;

namespace RepCount.Domain.Tests
{
    public class ExerciseMeasurementTests
    {
        [Fact]
        public void CreateExercise_WithValidMeasurements_ShouldSucceed()
        {
            // Arrange
            var measurements =
                ExerciseMeasurement.Repetitions |
                ExerciseMeasurement.Weight;

            // Act
            var exercise = new Exercise(
                "Squat",
                ExerciseCategory.Strength,
                measurements);

            // Assert
            Assert.Equal("Squat", exercise.Name);
            Assert.Equal(measurements, exercise.Measurements);
        }

        [Fact]
        public void CreateExercise_WithNoMeasurements_ShouldThrowException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Exercise(
                    "Squat",
                    ExerciseCategory.Strength,
                    ExerciseMeasurement.None));
        }

        [Fact]
        public void CreateExercise_WithMultipleMeasurements_ShouldSupportAllSelectedMeasurements()
        {
            // Arrange
            var measurements =
                ExerciseMeasurement.Duration |
                ExerciseMeasurement.Distance;

            // Act
            var exercise = new Exercise(
                "Walking",
                ExerciseCategory.Cardio,
                measurements);

            // Assert
            Assert.True(exercise.Measurements.HasFlag(ExerciseMeasurement.Duration));
            Assert.True(exercise.Measurements.HasFlag(ExerciseMeasurement.Distance));
        }

    }
}
