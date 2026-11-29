namespace RepCount.Domain.Exercises
{
    [Flags]
    public enum ExerciseMeasurement
    {
        None = 0,
        Repetitions = 1,
        Weight = 2,
        Duration = 4,
        Distance = 8
    }
}
