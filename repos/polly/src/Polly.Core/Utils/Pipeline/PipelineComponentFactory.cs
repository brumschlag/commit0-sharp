using Polly.Telemetry;

namespace Polly.Utils.Pipeline;
internal static class PipelineComponentFactory
{
    public static PipelineComponent FromPipeline(ResiliencePipeline pipeline)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent FromPipeline<T>(ResiliencePipeline<T> pipeline)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent FromStrategy(ResilienceStrategy strategy)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent FromStrategy<T>(ResilienceStrategy<T> strategy)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent WithDisposableCallbacks(PipelineComponent component, List<Action> callbacks)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent WithExecutionTracking(PipelineComponent component, TimeProvider timeProvider)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent CreateComposite(IReadOnlyList<PipelineComponent> components, ResilienceStrategyTelemetry telemetry, TimeProvider timeProvider)
    {
        throw new System.NotImplementedException();
    }

    public static PipelineComponent CreateReloadable(ReloadableComponent.Entry initial, Func<ReloadableComponent.Entry> factory)
    {
        throw new System.NotImplementedException();
    }
}