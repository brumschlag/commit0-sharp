Feature: Retry RetryResilienceStrategy
  Behavior derived from hidden oracle test class RetryResilienceStrategyTests (Retry/RetryResilienceStrategyTests).

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_EnsureResultNotDisposed @retry-resilience-strategy
  Scenario: execute async ensure result not disposed
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_CanceledBeforeExecution_EnsureNotExecuted @retry-resilience-strategy
  Scenario: execute async canceled before execution ensure not executed
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_CanceledDuringExecution_EnsureResultReturned @retry-resilience-strategy
  Scenario: execute async canceled during execution ensure result returned
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_ExceptionInExecution_EnsureResultReturned @retry-resilience-strategy
  Scenario: execute async exception in execution ensure result returned
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_CanceledDuringExecution_EnsureNotExecutedAgain @retry-resilience-strategy
  Scenario: execute async canceled during execution ensure not executed again
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_CanceledAfterExecution_EnsureNotExecutedAgain @retry-resilience-strategy
  Scenario: execute async canceled after execution ensure not executed again
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_CanceledDuringDelay_EnsureNotExecutedAgain @retry-resilience-strategy
  Scenario: execute async canceled during delay ensure not executed again
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.ExecuteAsync_MultipleRetries_EnsureDiscardedResultsDisposed @retry-resilience-strategy
  Scenario: execute async multiple retries ensure discarded results disposed
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.Retry_RetryCount_Respected @retry-resilience-strategy
  Scenario: retry retry count respected
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.RetryException_RetryCount_Respected @retry-resilience-strategy
  Scenario: retry exception retry count respected
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.RetryDelayGenerator_Respected @retry-resilience-strategy
  Scenario: retry delay generator respected
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.RetryDelayGenerator_ZeroDelay_NoTimeProviderCalls @retry-resilience-strategy
  Scenario: retry delay generator zero delay no time provider calls
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.IsLastAttempt_Ok @retry-resilience-strategy
  Scenario: is last attempt ok
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.OnRetry_EnsureCorrectArguments @retry-resilience-strategy
  Scenario: on retry ensure correct arguments
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.MaxDelay_EnsureRespected @retry-resilience-strategy
  Scenario: max delay ensure respected
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.OnRetry_EnsureExecutionTime @retry-resilience-strategy
  Scenario: on retry ensure execution time
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.Execute_NotHandledOriginalAttempt_EnsureAttemptReported @retry-resilience-strategy
  Scenario: execute not handled original attempt ensure attempt reported
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.Execute_NotHandledFinalAttempt_EnsureAttemptReported @retry-resilience-strategy
  Scenario: execute not handled final attempt ensure attempt reported
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.Execute_HandledFinalAttempt_EnsureAttemptReported @retry-resilience-strategy
  Scenario: execute handled final attempt ensure attempt reported
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.OnRetry_EnsureTelemetry @retry-resilience-strategy
  Scenario: on retry ensure telemetry
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.RetryDelayGenerator_EnsureCorrectArguments @retry-resilience-strategy
  Scenario: retry delay generator ensure correct arguments
    When I execute this scenario

  @hidden-test:Retry/RetryResilienceStrategyTests.RetryDelayGenerator_ReturnsNull_EnsureDefaultRetry @retry-resilience-strategy
  Scenario: retry delay generator returns null ensure default retry
    When I execute this scenario

