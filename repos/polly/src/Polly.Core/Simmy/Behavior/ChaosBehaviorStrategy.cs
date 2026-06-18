using Polly.Telemetry;

namespace Polly.Simmy.Behavior;
internal sealed class ChaosBehaviorStrategy : ChaosStrategy
{
    private readonly ResilienceStrategyTelemetry _telemetry;
    public ChaosBehaviorStrategy(ChaosBehaviorStrategyOptions options, ResilienceStrategyTelemetry telemetry) : base(options)
    {
        throw new System.NotImplementedException();
    }

    public Func<OnBehaviorInjectedArguments, ValueTask>? OnBehaviorInjected { get; }
    public Func<BehaviorGeneratorArguments, ValueTask> Behavior { get; }

    protected internal override async ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }
}