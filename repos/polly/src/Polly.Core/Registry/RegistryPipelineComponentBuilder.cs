using Polly.Telemetry;
using Polly.Utils.Pipeline;

namespace Polly.Registry;
/// <summary>
/// Builds a <see cref = "PipelineComponent"/> used by the registry.
/// </summary>
internal sealed class RegistryPipelineComponentBuilder<TBuilder, TKey>(Func<TBuilder> activator, TKey key, string builderName, string? instanceName, Action<TBuilder, ConfigureBuilderContext<TKey>> configure)
    where TBuilder : ResiliencePipelineBuilderBase where TKey : notnull
{
    private readonly Func<TBuilder> _activator = activator;
    private readonly TKey _key = key;
    private readonly string _builderName = builderName;
    private readonly string? _instanceName = instanceName;
    private readonly Action<TBuilder, ConfigureBuilderContext<TKey>> _configure = configure;
    internal (ResilienceContextPool? ContextPool, PipelineComponent Component) CreateComponent()
    {
        throw new System.NotImplementedException();
    }

    private (PipelineComponent Component, List<CancellationToken> ReloadTokens, ResilienceStrategyTelemetry Telemetry, TBuilder Instance) CreateBuilder()
    {
        throw new System.NotImplementedException();
    }
}