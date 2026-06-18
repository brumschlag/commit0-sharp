using System.Diagnostics.CodeAnalysis;

namespace Polly.Registry;
public sealed partial class ResiliencePipelineRegistry<TKey> : ResiliencePipelineProvider<TKey> where TKey : notnull
{
    private sealed class GenericRegistry<TResult> : IAsyncDisposable
    {
        private readonly Func<ResiliencePipelineBuilder<TResult>> _activator;
        private readonly ConcurrentDictionary<TKey, Action<ResiliencePipelineBuilder<TResult>, ConfigureBuilderContext<TKey>>> _builders;
        private readonly ConcurrentDictionary<TKey, ResiliencePipeline<TResult>> _pipelines;
        private readonly Func<TKey, string> _builderNameFormatter;
        private readonly Func<TKey, string>? _instanceNameFormatter;
        public GenericRegistry(Func<ResiliencePipelineBuilder<TResult>> activator, IEqualityComparer<TKey> builderComparer, IEqualityComparer<TKey> strategyComparer, Func<TKey, string> builderNameFormatter, Func<TKey, string>? instanceNameFormatter)
        {
            throw new System.NotImplementedException();
        }

        public bool TryGet(TKey key, [NotNullWhen(true)] out ResiliencePipeline<TResult>? strategy)
        {
            throw new System.NotImplementedException();
        }

        public ResiliencePipeline<TResult> GetOrAdd(TKey key, Action<ResiliencePipelineBuilder<TResult>, ConfigureBuilderContext<TKey>> configure)
        {
            throw new System.NotImplementedException();
        }

        public bool TryAddBuilder(TKey key, Action<ResiliencePipelineBuilder<TResult>, ConfigureBuilderContext<TKey>> configure)
        {
            throw new System.NotImplementedException();
        }

        public async ValueTask DisposeAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}