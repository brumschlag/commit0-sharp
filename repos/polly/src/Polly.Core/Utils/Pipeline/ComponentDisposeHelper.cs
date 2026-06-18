namespace Polly.Utils.Pipeline;
internal sealed class ComponentDisposeHelper : IAsyncDisposable
{
    private readonly PipelineComponent _component;
    private readonly DisposeBehavior _disposeBehavior;
    private bool _disposed;
    public ComponentDisposeHelper(PipelineComponent component, DisposeBehavior disposeBehavior)
    {
        throw new System.NotImplementedException();
    }

    public ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    public void EnsureNotDisposed()
    {
        throw new System.NotImplementedException();
    }

    private static void ThrowDisposed()
    {
        throw new System.NotImplementedException();
    }

    public ValueTask ForceDisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    private bool EnsureDisposable()
    {
        throw new System.NotImplementedException();
    }
}