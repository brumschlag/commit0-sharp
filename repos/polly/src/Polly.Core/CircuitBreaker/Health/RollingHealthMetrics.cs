namespace Polly.CircuitBreaker.Health;
/// <inheritdoc/>
internal sealed class RollingHealthMetrics : HealthMetrics
{
    private readonly TimeSpan _samplingDuration;
    private readonly TimeSpan _windowDuration;
    private readonly Queue<HealthWindow> _windows;
    private HealthWindow? _currentWindow;
    public RollingHealthMetrics(TimeSpan samplingDuration, short numberOfWindows, TimeProvider timeProvider) : base(timeProvider)
    {
        throw new System.NotImplementedException();
    }

    public override void IncrementSuccess()
    {
        throw new System.NotImplementedException();
    }

    public override void IncrementFailure()
    {
        throw new System.NotImplementedException();
    }

    public override void Reset()
    {
        throw new System.NotImplementedException();
    }

    public override HealthInfo GetHealthInfo()
    {
        throw new System.NotImplementedException();
    }

    private HealthWindow UpdateCurrentWindow()
    {
        throw new System.NotImplementedException();
    }

    private sealed class HealthWindow
    {
        public int Successes { get; set; }
        public int Failures { get; set; }
        public DateTimeOffset StartedAt { get; set; }
    }
}