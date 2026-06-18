namespace Polly.CircuitBreaker.Health;
internal readonly record struct HealthInfo(int Throughput, double FailureRate, int FailureCount)
{
    public static HealthInfo Create(int successes, int failures)
    {
        throw new System.NotImplementedException();
    }
}