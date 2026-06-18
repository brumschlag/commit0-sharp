using Polly.Telemetry;

namespace Polly.Simmy.Latency;
internal sealed class ChaosLatencyStrategy : ChaosStrategy
{
    private readonly TimeProvider _timeProvider;
    private readonly ResilienceStrategyTelemetry _telemetry;
    public ChaosLatencyStrategy(ChaosLatencyStrategyOptions options, TimeProvider timeProvider, ResilienceStrategyTelemetry telemetry) : base(options)
    {
        throw new System.NotImplementedException();
    }

    public Func<OnLatencyInjectedArguments, ValueTask>? OnLatencyInjected { get; }
    public Func<LatencyGeneratorArguments, ValueTask<TimeSpan>> LatencyGenerator { get; }
    public TimeSpan? Latency { get; }

    protected internal override async ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }
}