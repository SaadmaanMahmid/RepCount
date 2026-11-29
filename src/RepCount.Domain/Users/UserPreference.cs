using RepCount.Domain.Common;

namespace RepCount.Domain.Users
{
    public class UserPreference : Entity
    {
        public Guid UserProfileId { get; private set; }
        public string MeasurementUnit { get; private set; } = "Metric";
        public bool EnableNotifications { get; private set; }
        public bool EnableReminders { get; private set; }
        private UserPreference()
        {
        }
        public UserPreference(Guid userProfileId,
        string measurementUnit = "Metric",
        bool enableNotifications = true,
        bool enableReminders = true)
        {
            if (userProfileId == Guid.Empty)
                throw new ArgumentException("User profile ID is required.");

            UserProfileId = userProfileId;
            MeasurementUnit = ValidateMeasurementUnit(measurementUnit);
            EnableNotifications = enableNotifications;
            EnableReminders = enableReminders;
        }
        public void UpdateMeasurementUnit(string measurementUnit)
        {
            MeasurementUnit = ValidateMeasurementUnit(measurementUnit);
        }

        public void UpdateNotificationSettings(
            bool enableNotifications,
            bool enableReminders)
        {
            EnableNotifications = enableNotifications;
            EnableReminders = enableReminders;
        }

        private static string ValidateMeasurementUnit(string measurementUnit)
        {
            if (measurementUnit is not ("Metric" or "Imperial"))
                throw new ArgumentException("Measurement unit must be Metric or Imperial.");

            return measurementUnit;
        }
    }
}
