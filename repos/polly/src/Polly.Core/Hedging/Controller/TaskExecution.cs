using Polly.Hedging.Utils;
using Polly.Telemetry;

namespace Polly.Hedging.Controller;
#pragma warning disable CA1031 // Do not catch general exception types

/// <summary>
/// Represents a single hedging attempt execution alongside all the necessary resources. These are:
///
/// <list type="bullet">
/// <item>
/// Distinct <see cref = "ResilienceContext"/> instance for this execution.
/// One exception are primary task where the main context is reused.
/// </item>
/// <item>
/// The cancellation token associated with the execution.
/// </item>
/// </list>
/// </summary>
internal sealed class TaskExecution<T>
{
    private readonly ResilienceContext _cachedContext = ResilienceContextPool.Shared.Get();
    private readonly CancellationTokenSourcePool _cancellationTokenSourcePool;
    private readonly TimeProvider _timeProvider;
    private readonly ResilienceStrategyTelemetry _telemetry;
    private readonly HedgingHandler<T> _handler;
    private CancellationTokenSource? _cancellationSource;
    private CancellationTokenRegistration _cancellationRegistration;
    private ResilienceContext? _activeContext;
    private long _startExecutionTimestamp;
    private long _stopExecutionTimestamp;
    public TaskExecution(HedgingHandler<T> handler, CancellationTokenSourcePool cancellationTokenSourcePool, TimeProvider timeProvider, ResilienceStrategyTelemetry telemetry)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Gets the task that represents the execution of the hedged task.
    /// </summary>
    /// <remarks>
    /// This property is not-null once the <see cref = "TaskExecution{T}"/> is initialized.
    /// Awaiting this task will never throw as all exceptions are caught and stored
    /// into <see cref = "Outcome"/> property.
    /// </remarks>
    public Task? ExecutionTaskSafe { get; private set; }
    public Outcome<T> Outcome { get; private set; }
    public bool IsHandled { get; private set; }
    public bool IsAccepted { get; private set; }
    public ResilienceContext Context => _activeContext ?? throw new InvalidOperationException("TaskExecution is not initialized.");
    public HedgedTaskType Type { get; set; }
    public Action<TaskExecution<T>>? OnReset { get; set; }
    public TimeSpan ExecutionTime => _timeProvider.GetElapsedTime(_startExecutionTimestamp, _stopExecutionTimestamp);
    public int AttemptNumber { get; private set; }

    public void AcceptOutcome()
    {
        throw new System.NotImplementedException();
    }

    public void Cancel()
    {
        throw new System.NotImplementedException();
    }

    public async ValueTask<bool> InitializeAsync<TState>(HedgedTaskType type, ResilienceContext primaryContext, Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, TState state, int attemptNumber)
    {
        AttemptNumber = attemptNumber;
        Type = type;
        _cancellationSource = _cancellationTokenSourcePool.Get(System.Threading.Timeout.InfiniteTimeSpan);
        _startExecutionTimestamp = _timeProvider.GetTimestamp();
        _activeContext = _cachedContext;
        _activeContext.InitializeFrom(primaryContext, _cancellationSource!.Token);
#if NET
        _cancellationRegistration = primaryContext.CancellationToken.UnsafeRegister(static o => ((CancellationTokenSource)o!).Cancel(), _cancellationSource);
#else
        _cancellationRegistration = primaryContext.CancellationToken.Register(static o => ((CancellationTokenSource)o!).Cancel(), _cancellationSource);
#endif
        if (type == HedgedTaskType.Secondary)
        {
            Func<ValueTask<Outcome<T>>>? action = null;
            if (!_handler.IsDefaultActionGenerator)
            {
                try
                {
                    action = _handler.ActionGenerator(CreateArguments(primaryCallback, primaryContext, state, attemptNumber));
                    if (action == null)
                    {
                        await ResetAsync().ConfigureAwait(false);
                        return false;
                    }
                }
                catch (Exception e)
                {
                    _stopExecutionTimestamp = _timeProvider.GetTimestamp();
                    ExecutionTaskSafe = UpdateOutcomeAsync(new(e));
                    return true;
                }
            }

            var args = new OnHedgingArguments<T>(primaryContext, Context, attemptNumber - 1);
            _telemetry.Report(new(ResilienceEventSeverity.Warning, HedgingConstants.OnHedgingEventName), Context, args);
            if (_handler.OnHedging is { } onHedging)
            {
                await onHedging(args).ConfigureAwait(Context.ContinueOnCapturedContext);
            }

            ExecutionTaskSafe = ExecuteSecondaryActionAsync(action, primaryCallback, state, primaryContext.IsSynchronous);
        }
        else
        {
            ExecutionTaskSafe = ExecutePrimaryActionAsync(primaryCallback, state);
        }

        return true;
    }

    private HedgingActionGeneratorArguments<T> CreateArguments<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, ResilienceContext primaryContext, TState state, int attempt)
    {
        throw new System.NotImplementedException();
    }

    public async ValueTask ResetAsync()
    {
        throw new System.NotImplementedException();
    }

    [DebuggerDisableUserUnhandledExceptions]
    private async Task ExecuteSecondaryActionAsync<TState>(Func<ValueTask<Outcome<T>>>? action, Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, TState state, bool isSynchronous)
    {
        throw new System.NotImplementedException();
    }

    private ValueTask<Outcome<T>> ExecuteSecondaryActionSync<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, TState state)
    {
        throw new System.NotImplementedException();
    }

    [DebuggerDisableUserUnhandledExceptions]
    private async Task ExecutePrimaryActionAsync<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, TState state)
    {
        throw new System.NotImplementedException();
    }

    private async Task UpdateOutcomeAsync(Outcome<T> outcome)
    {
        throw new System.NotImplementedException();
    }
}