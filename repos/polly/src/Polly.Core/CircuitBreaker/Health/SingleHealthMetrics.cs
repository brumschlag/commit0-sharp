namespace Polly.CircuitBreaker.Health;
/// <inheritdoc/>
internal sealed class SingleHealthMetrics : HealthMetrics
{
    private readonly TimeSpan _samplingDuration;
    private int _successes;
    private int _failures;
    private DateTimeOffset _startedAt;
    public SingleHealthMetrics(TimeSpan samplingDuration, TimeProvider timeProvider) : base(timeProvider)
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

    private void TryReset()
    {
        throw new System.NotImplementedException();
    }
}