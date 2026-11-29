using RepCount.Domain.Goals;

namespace RepCount.Domain.Tests
{
    public class ChallengeParticipationTests
    {
        [Fact]
        public void CreateParticipation_WithValidDetails_ShouldStartAsJoined()
        {
            var challengeId = Guid.NewGuid();
            var userProfileId = Guid.NewGuid();

            var participation = new ChallengeParticipation(
                challengeId,
                userProfileId);

            Assert.NotEqual(Guid.Empty, participation.Id);
            Assert.Equal(challengeId, participation.ChallengeId);
            Assert.Equal(userProfileId, participation.UserProfileId);
            Assert.Equal(ChallengeParticipationStatus.Joined, participation.Status);
        }

        [Fact]
        public void CreateParticipation_WithEmptyChallengeId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new ChallengeParticipation(
                    Guid.Empty,
                    Guid.NewGuid()));
        }

        [Fact]
        public void CreateParticipation_WithEmptyUserProfileId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new ChallengeParticipation(
                    Guid.NewGuid(),
                    Guid.Empty));
        }

        [Fact]
        public void CompleteParticipation_WhenJoined_ShouldChangeStatusToCompleted()
        {
            var participation = CreateParticipation();

            participation.Complete();

            Assert.Equal(
                ChallengeParticipationStatus.Completed,
                participation.Status);
        }

        [Fact]
        public void WithdrawParticipation_WhenJoined_ShouldChangeStatusToWithdrawn()
        {
            var participation = CreateParticipation();

            participation.Withdraw();

            Assert.Equal(
                ChallengeParticipationStatus.Withdrawn,
                participation.Status);
        }

        [Fact]
        public void CompleteParticipation_AfterWithdrawal_ShouldThrowException()
        {
            var participation = CreateParticipation();

            participation.Withdraw();

            Assert.Throws<InvalidOperationException>(() =>
                participation.Complete());
        }

        private static ChallengeParticipation CreateParticipation()
        {
            return new ChallengeParticipation(
                Guid.NewGuid(),
                Guid.NewGuid());
        }
    }
}
