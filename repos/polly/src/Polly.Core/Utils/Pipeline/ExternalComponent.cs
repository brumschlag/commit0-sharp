namespace Polly.Utils.Pipeline;
[DebuggerDisplay("{Component}")]
internal sealed class ExternalComponent : PipelineComponent
{
    public ExternalComponent(PipelineComponent component)
    {
        throw new System.NotImplementedException();
    }

    internal PipelineComponent Component { get; }

    internal override ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }

    public override ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }
}