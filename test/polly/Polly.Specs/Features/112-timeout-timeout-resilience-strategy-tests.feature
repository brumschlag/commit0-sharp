Feature: Timeout TimeoutResilienceStrategy
  Behavior derived from hidden oracle test class TimeoutResilienceStrategyTests (Timeout/TimeoutResilienceStrategyTests).

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_EnsureTimeoutGeneratorCalled @timeout-resilience-strategy
  Scenario: execute ensure timeout generator called
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_EnsureOnTimeoutCalled @timeout-resilience-strategy
  Scenario: execute ensure on timeout called
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_TimeoutGeneratorIsNull_FallsBackToTimeout @timeout-resilience-strategy
  Scenario: execute timeout generator is null falls back to timeout
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_Timeout_EnsureStackTrace @timeout-resilience-strategy
  Scenario: execute timeout ensure stack trace
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_Timeout_EnsureTelemetrySource @timeout-resilience-strategy
  Scenario: execute timeout ensure telemetry source
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_Cancelled_EnsureNoTimeout @timeout-resilience-strategy
  Scenario: execute cancelled ensure no timeout
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_CallerCancellation_EnsureExceptionCarriesCallerToken @timeout-resilience-strategy
  Scenario: execute caller cancellation ensure exception carries caller token
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_NoTimeoutOrCancellation_EnsureCancellationTokenRestored @timeout-resilience-strategy
  Scenario: execute no timeout or cancellation ensure cancellation token restored
    When I execute this scenario

  @hidden-test:Timeout/TimeoutResilienceStrategyTests.Execute_EnsureCancellationTokenRegistrationNotExecutedOnSynchronizationContext @timeout-resilience-strategy
  Scenario: execute ensure cancellation token registration not executed on synchronization context
    When I execute this scenario

