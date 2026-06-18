namespace Polly.CircuitBreaker;
internal sealed class CircuitBreakerResilienceStrategy<T> : ResilienceStrategy<T>, IDisposable
{
    private readonly Func<CircuitBreakerPredicateArguments<T>, ValueTask<bool>> _handler;
    private readonly CircuitStateController<T> _controller;
    private readonly IDisposable? _manualControlRegistration;
    public CircuitBreakerResilienceStrategy(Func<CircuitBreakerPredicateArguments<T>, ValueTask<bool>> handler, CircuitStateController<T> controller, CircuitBreakerStateProvider? stateProvider, CircuitBreakerManualControl? manualControl)
    {
        throw new System.NotImplementedException();
    }

    public void Dispose()
    {
        throw new System.NotImplementedException();
    }

    protected internal override async ValueTask<Outcome<T>> ExecuteCore<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> callback, ResilienceContext context, TState state)
    {
        throw new System.NotImplementedException();
    }
}