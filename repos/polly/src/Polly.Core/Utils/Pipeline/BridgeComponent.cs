namespace Polly.Utils.Pipeline;
[DebuggerDisplay("{Strategy}")]
internal sealed class BridgeComponent : BridgeComponentBase
{
    public BridgeComponent(ResilienceStrategy strategy) : base(strategy)
    {
        throw new System.NotImplementedException();
    }

    public ResilienceStrategy Strategy { get; }

    internal override ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }
}