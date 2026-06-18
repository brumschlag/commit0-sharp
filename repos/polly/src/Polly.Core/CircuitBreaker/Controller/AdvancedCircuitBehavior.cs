using Polly.CircuitBreaker.Health;

namespace Polly.CircuitBreaker;
internal sealed class AdvancedCircuitBehavior : CircuitBehavior
{
    private readonly HealthMetrics _metrics;
    private readonly double _failureRatio;
    private readonly int _minimumThroughput;
    public AdvancedCircuitBehavior(double failureRatio, int minimumThroughput, HealthMetrics metrics)
    {
        throw new System.NotImplementedException();
    }

    public override void OnActionSuccess(CircuitState currentState)
    {
        throw new System.NotImplementedException();
    }

    public override void OnActionFailure(CircuitState currentState, out bool shouldBreak)
    {
        throw new System.NotImplementedException();
    }

    public override void OnCircuitClosed()
    {
        throw new System.NotImplementedException();
    }

    public override int FailureCount => _metrics.GetHealthInfo().FailureCount;
    public override double FailureRate => _metrics.GetHealthInfo().FailureRate;
}