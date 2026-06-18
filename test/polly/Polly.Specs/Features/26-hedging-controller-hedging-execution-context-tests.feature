Feature: Hedging Controller HedgingExecutionContext
  Behavior derived from hidden oracle test class HedgingExecutionContextTests (Hedging/Controller/HedgingExecutionContextTests).

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Ctor_Ok @hedging-execution-context
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Initialize_Ok @hedging-execution-context
  Scenario: initialize ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.TryWaitForCompletedExecutionAsync_FinishedTask_Ok @hedging-execution-context
  Scenario: try wait for completed execution async finished task ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.TryWaitForCompletedExecutionAsync_ConcurrentExecution_Ok @hedging-execution-context
  Scenario: try wait for completed execution async concurrent execution ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.TryWaitForCompletedExecutionAsync_SynchronousExecution_Ok @hedging-execution-context
  Scenario: try wait for completed execution async synchronous execution ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.TryWaitForCompletedExecutionAsync_TwiceWhenSecondaryGeneratorNotRegistered_Ok @hedging-execution-context
  Scenario: try wait for completed execution async twice when secondary generator not registered ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.TryWaitForCompletedExecutionAsync_TwiceWhenSecondaryGeneratorRegistered_Ok @hedging-execution-context
  Scenario: try wait for completed execution async twice when secondary generator registered ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.LoadExecutionAsync_MaxTasks_NoMoreTasksAdded @hedging-execution-context
  Scenario: load execution async max tasks no more tasks added
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.LoadExecutionAsync_EnsureCorrectAttemptNumber @hedging-execution-context
  Scenario: load execution async ensure correct attempt number
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.LoadExecution_NoMoreTasks_Throws @hedging-execution-context
  Scenario: load execution no more tasks throws
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Complete_NoTasks_EnsureCleaned @hedging-execution-context
  Scenario: complete no tasks ensure cleaned
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Complete_NoAcceptedTasks_ShouldNotThrow @hedging-execution-context
  Scenario: complete no accepted tasks should not throw
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Complete_MultipleAcceptedTasks_ShouldNotThrow @hedging-execution-context
  Scenario: complete multiple accepted tasks should not throw
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Complete_EnsurePendingTasksCleaned @hedging-execution-context
  Scenario: complete ensure pending tasks cleaned
    When I execute this scenario

  @hidden-test:Hedging/Controller/HedgingExecutionContextTests.Complete_EnsureCleaned @hedging-execution-context
  Scenario: complete ensure cleaned
    When I execute this scenario

