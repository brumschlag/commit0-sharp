using Polly.Telemetry;

namespace Polly.Simmy.Fault;
internal sealed class ChaosFaultStrategy : ChaosStrategy
{
    private readonly ResilienceStrategyTelemetry _telemetry;
    public ChaosFaultStrategy(ChaosFaultStrategyOptions options, ResilienceStrategyTelemetry telemetry) : base(options)
    {
        throw new System.NotImplementedException();
    }

    public Func<OnFaultInjectedArguments, ValueTask>? OnFaultInjected { get; }
    public Func<FaultGeneratorArguments, ValueTask<Exception?>> FaultGenerator { get; }

    protected internal override async ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }
}