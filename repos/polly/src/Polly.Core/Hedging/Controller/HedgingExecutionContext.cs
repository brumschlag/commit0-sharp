using Polly.Hedging.Controller;

namespace Polly.Hedging.Utils;
/// <summary>
/// The context associated with an execution of hedging resilience strategy.
/// It holds the resources for all executed hedged tasks (primary + secondary) and is responsible for resource disposal.
/// </summary>
internal sealed class HedgingExecutionContext<T> : IAsyncDisposable
{
    public readonly record struct ExecutionInfo<TResult>(TaskExecution<T>? Execution, bool Loaded, Outcome<TResult>? Outcome);
    private readonly List<TaskExecution<T>> _tasks = [];
    private readonly List<TaskExecution<T>> _executingTasks = [];
    private readonly ObjectPool<TaskExecution<T>> _executionPool;
    private readonly TimeProvider _timeProvider;
    private readonly int _maxAttempts;
    private readonly Action<HedgingExecutionContext<T>> _onReset;
    public HedgingExecutionContext(ObjectPool<TaskExecution<T>> executionPool, TimeProvider timeProvider, int maxAttempts, Action<HedgingExecutionContext<T>> onReset)
    {
        throw new System.NotImplementedException();
    }

    internal void Initialize(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }

    public int LoadedTasks => _tasks.Count;
    public ResilienceContext? PrimaryContext { get; private set; }
    public bool IsInitialized => PrimaryContext != null;
    public IReadOnlyList<TaskExecution<T>> Tasks => _tasks;
    private bool ContinueOnCapturedContext => PrimaryContext!.ContinueOnCapturedContext;

    public async ValueTask<ExecutionInfo<T>> LoadExecutionAsync<TState>(Func<ResilienceContext, TState, ValueTask<Outcome<T>>> primaryCallback, TState state)
    {
        throw new System.NotImplementedException();
    }

    public async ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    public async ValueTask<TaskExecution<T>?> TryWaitForCompletedExecutionAsync(TimeSpan hedgingDelay)
    {
        // before doing anything expensive, let's check whether any existing task is already completed
        if (TryRemoveExecutedTask()is TaskExecution<T> execution)
        {
            return execution;
        }

        if (LoadedTasks == _maxAttempts)
        {
            await WaitForTaskCompetitionAsync().ConfigureAwait(ContinueOnCapturedContext);
            var task = TryRemoveExecutedTask();
            Debug.Assert(task != null, "There must be a completed task after awaiting for an executing task");
            return task;
        }

        if (hedgingDelay == TimeSpan.Zero || LoadedTasks == 0)
        {
            // just load the next task
            return null;
        }

        // Stryker disable once equality : no means to test this, stryker changes '<' to '<=' where 0 is already covered in the branch above
        if (hedgingDelay < TimeSpan.Zero)
        {
            await WaitForTaskCompetitionAsync().ConfigureAwait(ContinueOnCapturedContext);
            var task = TryRemoveExecutedTask();
            Debug.Assert(task != null, "There must be a completed task after awaiting for an executing task");
            return task;
        }

#if NET8_0_OR_GREATER
        var whenAnyHedgedTask = WaitForTaskCompetitionAsync();
        await whenAnyHedgedTask.WaitAsync(hedgingDelay, _timeProvider, PrimaryContext!.CancellationToken)
            .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing | (ContinueOnCapturedContext ? ConfigureAwaitOptions.ContinueOnCapturedContext : 0));

        if (!whenAnyHedgedTask.IsCompleted)
        {
            return null;
        }
#else
        using var delayTaskCancellation = CancellationTokenSource.CreateLinkedTokenSource(PrimaryContext!.CancellationToken);
        var delayTask = _timeProvider.Delay(hedgingDelay, delayTaskCancellation.Token);
        var whenAnyHedgedTask = WaitForTaskCompetitionAsync();
        var completedTask = await Task.WhenAny(whenAnyHedgedTask, delayTask).ConfigureAwait(ContinueOnCapturedContext);
        if (completedTask == delayTask)
        {
            return null;
        }

        delayTaskCancellation.Cancel();
#endif
        var completed = TryRemoveExecutedTask();
        Debug.Assert(completed != null, "There must be a completed task after awaiting for an executing task");
        return completed;
    }

    private ExecutionInfo<T> CreateExecutionInfoWhenNoExecution()
    {
        throw new System.NotImplementedException();
    }

    private Task WaitForTaskCompetitionAsync()
    {
        throw new System.NotImplementedException();
    }

    private TaskExecution<T>? TryRemoveExecutedTask()
    {
        throw new System.NotImplementedException();
    }

    private void UpdateOriginalContext()
    {
        throw new System.NotImplementedException();
    }

    private void Reset()
    {
        throw new System.NotImplementedException();
    }
}