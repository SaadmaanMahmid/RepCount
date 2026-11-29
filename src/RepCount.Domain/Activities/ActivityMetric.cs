using RepCount.Domain.Common;

namespace RepCount.Domain.Activities
{
    public class ActivityMetric : Entity
    {
        public Guid ActivityRecordId { get; private set; }
        public string MetricType { get; private set; } = string.Empty;
        public decimal Value { get; private set; }
        public string Unit { get; private set; } = string.Empty;

        private ActivityMetric()
        {
        }

        public ActivityMetric(Guid activityRecordId, string metricType, decimal value, string unit)
        {
            if (activityRecordId == Guid.Empty)
                throw new ArgumentException("Activity record ID is required.");
            if (string.IsNullOrWhiteSpace(metricType))
                throw new ArgumentException("Metric type is required.");
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Metric value cannot be negative.");
            if (string.IsNullOrWhiteSpace(unit))
                throw new ArgumentException("Metric unit is required.");

            ActivityRecordId = activityRecordId;
            MetricType = metricType.Trim();
            Value = value;
            Unit = unit.Trim();
        }
    }
}
