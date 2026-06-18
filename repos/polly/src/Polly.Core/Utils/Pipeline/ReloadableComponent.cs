using Polly.Telemetry;

namespace Polly.Utils.Pipeline;
#pragma warning disable CA1031 // Do not catch general exception types

internal sealed class ReloadableComponent : PipelineComponent
{
    public const string ReloadFailedEvent = "ReloadFailed";
    public const string DisposeFailedEvent = "DisposeFailed";
    public const string OnReloadEvent = "OnReload";
    private readonly Func<Entry> _factory;
    private ResilienceStrategyTelemetry _telemetry;
    private CancellationTokenSource? _tokenSource;
    public ReloadableComponent(Entry entry, Func<Entry> factory)
    {
        throw new System.NotImplementedException();
    }

    public PipelineComponent Component { get; private set; }

    internal override ValueTask<Outcome<TResult>> ExecuteCore<TResult, TState>(Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }

    public override ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    private void TryRegisterOnReload(List<CancellationToken> reloadTokens)
    {
        if (reloadTokens.Count == 0)
        {
            return;
        }

        _tokenSource = CancellationTokenSource.CreateLinkedTokenSource([..reloadTokens]);
#if NET
        _ = _tokenSource.Token.UnsafeRegister(static s => ((ReloadableComponent)s!).Reload(), this);
#else
        _ = _tokenSource.Token.Register(static s => ((ReloadableComponent)s!).Reload(), this);
#endif
    }

    private void Reload()
    {
        throw new System.NotImplementedException();
    }

    private async Task DisposeDiscardedComponentSafeAsync(PipelineComponent component)
    {
        throw new System.NotImplementedException();
    }

    internal sealed record ReloadFailedArguments(Exception Exception);
    internal sealed record DisposedFailedArguments(Exception Exception);
#pragma warning disable S2094 // Classes should not be empty

#pragma warning disable S3253 // Constructor and destructor declarations should not be redundant

    internal sealed record OnReloadArguments();
#pragma warning restore S3253 // Constructor and destructor declarations should not be redundant

#pragma warning restore S2094 // Classes should not be empty

    internal sealed record Entry(PipelineComponent Component, List<CancellationToken> ReloadTokens, ResilienceStrategyTelemetry Telemetry);
}