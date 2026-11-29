using RepCount.Domain.Motivation;

namespace RepCount.Domain.Tests
{
    public class WorkoutStreakTests
    {
        [Fact]
        public void NewWorkoutStreak_ShouldStartAtZero()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            Assert.Equal(0, streak.CurrentCount);
            Assert.Equal(0, streak.LongestCount);
            Assert.Null(streak.LastActivityDate);
        }

        [Fact]
        public void FirstQualifyingActivity_ShouldStartStreakAtOne()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));

            Assert.Equal(1, streak.CurrentCount);
            Assert.Equal(1, streak.LongestCount);
        }

        [Fact]
        public void ConsecutiveActivity_ShouldIncrementCurrentStreak()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 2));

            Assert.Equal(2, streak.CurrentCount);
            Assert.Equal(2, streak.LongestCount);
        }

        [Fact]
        public void MultipleConsecutiveActivities_ShouldBuildStreak()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 2));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 3));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 4));

            Assert.Equal(4, streak.CurrentCount);
            Assert.Equal(4, streak.LongestCount);
        }

        [Fact]
        public void SameDayActivity_ShouldNotIncrementStreak()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));

            Assert.Equal(1, streak.CurrentCount);
            Assert.Equal(1, streak.LongestCount);
        }

        [Fact]
        public void MissedDay_ShouldResetCurrentStreakAndPreserveLongest()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 1));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 2));
            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 3));

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 5));

            Assert.Equal(1, streak.CurrentCount);
            Assert.Equal(3, streak.LongestCount);
        }

        [Fact]
        public void OlderActivityDate_ShouldThrowException()
        {
            var streak = new WorkoutStreak(Guid.NewGuid());

            streak.RecordQualifyingActivity(new DateOnly(2026, 11, 3));

            Assert.Throws<InvalidOperationException>(() =>
                streak.RecordQualifyingActivity(new DateOnly(2026, 11, 2)));
        }
    }
}
