using Polly.Telemetry;

namespace Polly.Retry;
internal sealed class RetryResilienceStrategy<T> : ResilienceStrategy<T>
{
    private readonly TimeProvider _timeProvider;
    private readonly ResilienceStrategyTelemetry _telemetry;
    private readonly Func<double> _randomizer;
    public RetryResilienceStrategy(RetryStrategyOptions<T> options, TimeProvider timeProvider, ResilienceStrategyTelemetry telemetry)
    {
        throw new System.NotImplementedException();
    }

    public TimeSpan BaseDelay { get; }
    public TimeSpan? MaxDelay { get; }
    public DelayBackoffType BackoffType { get; }
    public int RetryCount { get; }
    public Func<RetryPredicateArguments<T>, ValueTask<bool>> ShouldHandle { get; }
    public Func<RetryDelayGeneratorArguments<T>, ValueTask<TimeSpan?>>? DelayGenerator { get; }
    public bool UseJitter { get; }
    public Func<OnRetryArguments<T>, ValueTask>? OnRetry { get; }

    protected internal override async ValueTask<Outcome<T>> ExecuteCore<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }

    internal bool IsLastAttempt(int attempt, out bool incrementAttempts)
    {
        throw new System.NotImplementedException();
    }
}