using RepCount.Domain.Activities;

namespace RepCount.Domain.Tests
{
    public class ActivityRecordTests
    {
        [Fact]
        public void CreateActivityRecord_WithValidDetails_ShouldCreateRecord()
        {
            var userProfileId = Guid.NewGuid();
            var activityTypeId = Guid.NewGuid();
            var startedAt = DateTimeOffset.UtcNow;

            var record = new ActivityRecord(
                userProfileId,
                activityTypeId,
                startedAt,
                30,
                "Morning walk");

            Assert.NotEqual(Guid.Empty, record.Id);
            Assert.Equal(userProfileId, record.UserProfileId);
            Assert.Equal(activityTypeId, record.ActivityTypeId);
            Assert.Equal(startedAt, record.StartedAt);
            Assert.Equal(30, record.DurationMinutes);
            Assert.Equal("Morning walk", record.Notes);
        }

        [Fact]
        public void CreateActivityRecord_WithEmptyUserProfileId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new ActivityRecord(
                    Guid.Empty,
                    Guid.NewGuid(),
                    DateTimeOffset.UtcNow,
                    30,
                    string.Empty));
        }

        [Fact]
        public void CreateActivityRecord_WithEmptyActivityTypeId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new ActivityRecord(
                    Guid.NewGuid(),
                    Guid.Empty,
                    DateTimeOffset.UtcNow,
                    30,
                    string.Empty));
        }

        [Fact]
        public void CreateActivityRecord_WithZeroDuration_ShouldThrowException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ActivityRecord(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    DateTimeOffset.UtcNow,
                    0,
                    String.Empty));
        }

        [Fact]
        public void CreateActivityRecord_WithNegativeDuration_ShouldThrowException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ActivityRecord(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    DateTimeOffset.UtcNow,
                    -10,
                    string.Empty));
        }

        [Fact]
        public void CreateActivityRecord_WithoutNotes_ShouldAllowEmptyNotes()
        {
            var record = new ActivityRecord(
                Guid.NewGuid(),
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                20,
                string.Empty);

            Assert.Equal(string.Empty, record.Notes);
        }
        
    }
}
