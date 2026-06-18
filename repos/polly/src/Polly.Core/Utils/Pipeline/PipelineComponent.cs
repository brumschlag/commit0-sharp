namespace Polly.Utils.Pipeline;
/// <summary>
/// Represents a single component of a resilience pipeline.
/// </summary>
/// <remarks>
/// The component of the pipeline can be either a strategy, a generic strategy or a whole pipeline.
/// </remarks>
internal abstract class PipelineComponent : IAsyncDisposable
{
    public static PipelineComponent Empty { get; } = new NullComponent();
    internal ResilienceStrategyOptions? Options { get; set; }

    internal abstract ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state);
    internal TResult ExecuteCoreSync<TResult, TState>(Func<ResilienceContext, TState, TResult> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }

    public abstract ValueTask DisposeAsync();
    private sealed class NullComponent : PipelineComponent
    {
        internal override ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
        {
            throw new System.NotImplementedException();
        }

        public override ValueTask DisposeAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}