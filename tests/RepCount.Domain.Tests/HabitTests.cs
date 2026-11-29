using RepCount.Domain.Motivation;

namespace RepCount.Domain.Tests
{
    public class HabitTests
    {
        [Fact]
        public void CreateHabit_WithValidDetails_ShouldCreateHabit()
        {
            var userProfileId = Guid.NewGuid();

            var habit = new Habit(
                userProfileId,
                "Morning walk",
                "Walk for 20 minutes",
                HabitFrequency.Daily);

            Assert.NotEqual(Guid.Empty, habit.Id);
            Assert.Equal(userProfileId, habit.UserProfileId);
            Assert.Equal("Morning walk", habit.Name);
            Assert.Equal("Walk for 20 minutes", habit.Description);
            Assert.Equal(HabitFrequency.Daily, habit.Frequency);
            Assert.True(habit.IsActive);
        }

        [Fact]
        public void CreateHabit_WithEmptyUserProfileId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new Habit(
                    Guid.Empty,
                    "Morning walk",
                    "Walk for 20 minutes",
                    HabitFrequency.Daily));
        }

        [Fact]
        public void CompleteHabit_ShouldAddCompletion()
        {
            var habit = CreateHabit();
            var completionDate = new DateOnly(2026, 11, 29);

            habit.Complete(completionDate);

            Assert.Single(habit.Completions);
            Assert.Equal(completionDate, habit.Completions.First().CompletedOn);
        }

        [Fact]
        public void CompleteHabit_TwiceOnSameDate_ShouldThrowException()
        {
            var habit = CreateHabit();
            var completionDate = new DateOnly(2026, 11, 29);

            habit.Complete(completionDate);

            Assert.Throws<InvalidOperationException>(() =>
                habit.Complete(completionDate));
        }

        [Fact]
        public void CompleteHabit_AfterDeactivation_ShouldThrowException()
        {
            var habit = CreateHabit();

            habit.Deactivate();

            Assert.Throws<InvalidOperationException>(() =>
                habit.Complete(new DateOnly(2026, 11, 29)));
        }

        [Fact]
        public void UpdateDetails_WithValidDetails_ShouldUpdateHabit()
        {
            var habit = CreateHabit();

            habit.UpdateDetails(
                "Evening stretching",
                "Stretch for 10 minutes",
                HabitFrequency.Weekly);

            Assert.Equal("Evening stretching", habit.Name);
            Assert.Equal("Stretch for 10 minutes", habit.Description);
            Assert.Equal(HabitFrequency.Weekly, habit.Frequency);
        }

        private static Habit CreateHabit()
        {
            return new Habit(
                Guid.NewGuid(),
                "Morning walk",
                "Walk for 20 minutes",
                HabitFrequency.Daily);
        }
    }
}
