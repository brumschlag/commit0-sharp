using Polly.Telemetry;

namespace Polly.CircuitBreaker;
/// <summary>
/// Thread-safe controller that holds and manages the circuit breaker state transitions.
/// </summary>
internal sealed class CircuitStateController<T> : IDisposable
{
    private readonly object _lock = new();
    private readonly ScheduledTaskExecutor _executor = new();
    private readonly Func<OnCircuitOpenedArguments<T>, ValueTask>? _onOpened;
    private readonly Func<OnCircuitClosedArguments<T>, ValueTask>? _onClosed;
    private readonly Func<OnCircuitHalfOpenedArguments, ValueTask>? _onHalfOpen;
    private readonly TimeProvider _timeProvider;
    private readonly ResilienceStrategyTelemetry _telemetry;
    private readonly CircuitBehavior _behavior;
    private readonly TimeSpan _breakDuration;
    private readonly Func<BreakDurationGeneratorArguments, ValueTask<TimeSpan>>? _breakDurationGenerator;
    private DateTimeOffset _blockedUntil;
    private CircuitState _circuitState = CircuitState.Closed;
    private Outcome<T>? _lastOutcome;
    private Exception? _breakingException;
    private bool _disposed;
    private int _halfOpenAttempts;
#pragma warning disable S107
    public CircuitStateController(TimeSpan breakDuration, Func<OnCircuitOpenedArguments<T>, ValueTask>? onOpened, Func<OnCircuitClosedArguments<T>, ValueTask>? onClosed, Func<OnCircuitHalfOpenedArguments, ValueTask>? onHalfOpen, CircuitBehavior behavior, TimeProvider timeProvider, ResilienceStrategyTelemetry telemetry, Func<BreakDurationGeneratorArguments, ValueTask<TimeSpan>>? breakDurationGenerator)
    {
        throw new System.NotImplementedException();
    }

    public CircuitState CircuitState
    {
        get
        {
            throw new System.NotImplementedException();
        }
    }

    public Exception? LastException
    {
        get
        {
            throw new System.NotImplementedException();
        }
    }

    public Outcome<T>? LastHandledOutcome
    {
        get
        {
            throw new System.NotImplementedException();
        }
    }

    public Task IsolateCircuitAsync(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    public Task CloseCircuitAsync(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    public ValueTask<Outcome<T>?> OnActionPreExecuteAsync(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    private static async ValueTask<Outcome<T>?> WaitHalfOpenTask(Task task, bool continueOnCapturedContext)
    {
        throw new System.NotImplementedException();
    }

    public Task OnUnhandledOutcomeAsync(Outcome<T> outcome, ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    public Task OnHandledOutcomeAsync(Outcome<T> outcome, ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    public void Dispose()
    {
        throw new System.NotImplementedException();
    }

    internal static Task ExecuteScheduledTaskAsync(Task task, ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    private static bool IsDateTimeOverflow(DateTimeOffset utcNow, TimeSpan breakDuration)
    {
        throw new System.NotImplementedException();
    }

#if NET8_0_OR_GREATER
    private void EnsureNotDisposed()
        => ObjectDisposedException.ThrowIf(_disposed, this);
#else
    private void EnsureNotDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(CircuitStateController<T>));
        }
    }

#endif
    private Task CloseCircuit_NeedsLock(Outcome<T> outcome, bool manual, ResilienceContext context)
    {
        _blockedUntil = DateTimeOffset.MinValue;
        _lastOutcome = null;
        _halfOpenAttempts = 0;
        CircuitState priorState = _circuitState;
        _circuitState = CircuitState.Closed;
        _behavior.OnCircuitClosed();
        if (priorState != CircuitState.Closed)
        {
            var args = new OnCircuitClosedArguments<T>(context, outcome, manual);
            _telemetry.Report<OnCircuitClosedArguments<T>, T>(new(ResilienceEventSeverity.Information, CircuitBreakerConstants.OnCircuitClosed), args);
            if (_onClosed is not null)
            {
                return _executor.ScheduleTask(() => _onClosed(args).AsTask());
            }
        }

        return Task.CompletedTask;
    }

    private bool PermitHalfOpenCircuitTest_NeedsLock()
    {
        throw new System.NotImplementedException();
    }

    private void SetLastHandledOutcome_NeedsLock(Outcome<T> outcome)
    {
        throw new System.NotImplementedException();
    }

    private BrokenCircuitException CreateBrokenCircuitException()
    {
        throw new System.NotImplementedException();
    }

    private Task OpenCircuitFor_NeedsLock(Outcome<T> outcome, TimeSpan breakDuration, bool manual, ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    private Task ScheduleHalfOpenTask(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }
}