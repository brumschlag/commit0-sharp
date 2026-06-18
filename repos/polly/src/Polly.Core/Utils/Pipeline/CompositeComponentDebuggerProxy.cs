namespace Polly.Utils.Pipeline;
internal sealed class CompositeComponentDebuggerProxy
{
    private readonly CompositeComponent _pipeline;
    public CompositeComponentDebuggerProxy(CompositeComponent pipeline)
    {
        throw new System.NotImplementedException();
    }

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    public IEnumerable<PipelineComponent> Strategies => _pipeline.Components;
}