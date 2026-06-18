Feature: CircuitBreaker Controller ScheduledTaskExecutor
  Behavior derived from hidden oracle test class ScheduledTaskExecutorTests (CircuitBreaker/Controller/ScheduledTaskExecutorTests).

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.ScheduleTask_Success_EnsureExecuted @scheduled-task-executor
  Scenario: schedule task success ensure executed
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.ScheduleTask_OperationCanceledException_EnsureExecuted @scheduled-task-executor
  Scenario: schedule task operation canceled exception ensure executed
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.ScheduleTask_Exception_EnsureExecuted @scheduled-task-executor
  Scenario: schedule task exception ensure executed
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.ScheduleTask_Multiple_EnsureExecutionSerialized @scheduled-task-executor
  Scenario: schedule task multiple ensure execution serialized
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.Dispose_ScheduledTaskCancelled @scheduled-task-executor
  Scenario: dispose scheduled task cancelled
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.Dispose_WhenScheduledTaskExecuting @scheduled-task-executor
  Scenario: dispose when scheduled task executing
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.ScheduleTask_InlineContinuationDoesNotDeadlock @scheduled-task-executor
  Scenario: schedule task inline continuation does not deadlock
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/ScheduledTaskExecutorTests.Dispose_EnsureNoBackgroundProcessing @scheduled-task-executor
  Scenario: dispose ensure no background processing
    When I execute this scenario

