using RepCount.Domain.Common;

namespace RepCount.Domain.Progress
{
    public class PersonalRecord : Entity
    {
        public Guid UserProfileId { get; private set; }
        public Guid ExerciseId { get; private set; }
        public PersonalRecordType RecordType { get; private set; }
        public decimal RecordValue { get; private set; }
        public DateTimeOffset AchievedAt { get; private set; }

        private PersonalRecord()
        {
        }

        public PersonalRecord(
            Guid userProfileId,
            Guid exerciseId,
            PersonalRecordType recordType,
            decimal recordValue,
            DateTimeOffset achievedAt)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            if (exerciseId == Guid.Empty)
                throw new ArgumentException("Exercise ID is required.");

            if (!Enum.IsDefined(recordType))
                throw new ArgumentOutOfRangeException(nameof(recordType));

            if (recordValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(recordValue));

            UserProfileId = userProfileId;
            ExerciseId = exerciseId;
            RecordType = recordType;
            RecordValue = recordValue;
            AchievedAt = achievedAt;
        }
    }
}
