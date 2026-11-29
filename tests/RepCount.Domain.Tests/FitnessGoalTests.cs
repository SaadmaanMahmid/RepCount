using RepCount.Domain.Exercises;
using RepCount.Domain.Goals;
using RepCount.Domain.Workouts;
using Xunit;

namespace RepCount.Domain.Tests
{
    public class FitnessGoalTests
    {
        [Fact]
        public void CreateGoal_ShouldStartAsNotStarted()
        {
            var goal = new FitnessGoal(
                Guid.NewGuid(),
                "Walk 10,000 steps",
                GoalType.DailySteps,
                10000,
                DateOnly.FromDateTime(DateTime.Today),
                DateOnly.FromDateTime(DateTime.Today.AddDays(30)));

            Assert.Equal(GoalStatus.NotStarted, goal.Status);
        }

        [Fact]
        public void ActivateGoal_ShouldChangeStatusToActive()
        {
            var goal = CreateValidGoal();

            goal.Activate();

            Assert.Equal(GoalStatus.Active, goal.Status);
        }

        [Fact]
        public void RecordProgress_WhileActive_ShouldAddProgressEntry()
        {
            var goal = CreateValidGoal();
            goal.Activate();

            goal.RecordProgress(5000, DateTimeOffset.UtcNow);

            Assert.Single(goal.ProgressEntries);
        }

        [Fact]
        public void RecordProgress_ReachingTarget_ShouldCompleteGoal()
        {
            var goal = CreateValidGoal();
            goal.Activate();

            goal.RecordProgress(10000, DateTimeOffset.UtcNow);

            Assert.Equal(GoalStatus.Completed, goal.Status);
        }

        [Fact]
        public void RecordProgress_WhileNotStarted_ShouldThrowException()
        {
            var goal = CreateValidGoal();

            Assert.Throws<InvalidOperationException>(() =>
                goal.RecordProgress(5000, DateTimeOffset.UtcNow));
        }

        [Fact]
        public void CreateGoal_WithInvalidTarget_ShouldThrowException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new FitnessGoal(
                    Guid.NewGuid(),
                    "Walk 10,000 steps",
                    GoalType.DailySteps,
                    0,
                    DateOnly.FromDateTime(DateTime.Today),
                    DateOnly.FromDateTime(DateTime.Today.AddDays(30))));
        }

        [Fact]
        public void CreateGoal_WithEndDateBeforeStartDate_ShouldThrowException()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            Assert.Throws<ArgumentException>(() =>
                new FitnessGoal(
                    Guid.NewGuid(),
                    "Walk 10,000 steps",
                    GoalType.DailySteps,
                    10000,
                    today.AddDays(10),
                    today));
        }

        private static FitnessGoal CreateValidGoal()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            return new FitnessGoal(
                Guid.NewGuid(),
                "Walk 10,000 steps",
                GoalType.DailySteps,
                10000,
                today,
                today.AddDays(30));
        }
    }
}
