using RepCount.Domain.Common;

namespace RepCount.Domain.Goals
{
    public class ChallengeParticipation : Entity
    {
        public Guid ChallengeId { get; private set; }

        public Guid UserProfileId { get; private set; }

        public ChallengeParticipationStatus Status { get; private set; }

        public DateTimeOffset JoinedAt { get; private set; }

        private ChallengeParticipation()
        {
        }

        public ChallengeParticipation(Guid challengeId, Guid userProfileId)
        {
            if (challengeId == Guid.Empty)
                throw new ArgumentException("Challenge ID is required.");

            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            ChallengeId = challengeId;
            UserProfileId = userProfileId;
            Status = ChallengeParticipationStatus.Joined;
            JoinedAt = DateTimeOffset.UtcNow;
        }

        public void Complete()
        {
            if (Status != ChallengeParticipationStatus.Joined)
                throw new InvalidOperationException("Only joined participants can complete a challenge.");

            Status = ChallengeParticipationStatus.Completed;
        }

        public void Withdraw()
        {
            if (Status != ChallengeParticipationStatus.Joined)
                throw new InvalidOperationException("Only joined participants can withdraw.");

            Status = ChallengeParticipationStatus.Withdrawn;
        }
    }
 }
