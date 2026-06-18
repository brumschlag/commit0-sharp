using Polly.Hedging.Controller;
using Polly.Telemetry;

namespace Polly.Hedging.Utils;
internal sealed class HedgingController<T>
{
    private readonly ObjectPool<HedgingExecutionContext<T>> _contextPool;
    private readonly ObjectPool<TaskExecution<T>> _executionPool;
    private int _rentedContexts;
    private int _rentedExecutions;
    public HedgingController(ResilienceStrategyTelemetry telemetry, TimeProvider provider, HedgingHandler<T> handler, int maxAttempts)
    {
        throw new System.NotImplementedException();
    }

    public int RentedContexts => _rentedContexts;
    public int RentedExecutions => _rentedExecutions;

    public HedgingExecutionContext<T> GetContext(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }
}