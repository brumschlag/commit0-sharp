namespace Polly.Utils.Pipeline;
internal sealed class ComponentWithDisposeCallbacks : PipelineComponent
{
    private readonly List<Action> _callbacks;
    public ComponentWithDisposeCallbacks(PipelineComponent component, List<Action> callbacks)
    {
        throw new System.NotImplementedException();
    }

    internal PipelineComponent Component { get; }

    public override ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    internal override ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }

    private void ExecuteCallbacks()
    {
        throw new System.NotImplementedException();
    }
}