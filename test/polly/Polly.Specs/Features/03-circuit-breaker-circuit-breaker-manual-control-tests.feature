Feature: CircuitBreaker CircuitBreakerManualControl
  Behavior derived from hidden oracle test class CircuitBreakerManualControlTests (CircuitBreaker/CircuitBreakerManualControlTests).

  @hidden-test:CircuitBreaker/CircuitBreakerManualControlTests.ResetAsync_NotInitialized_Ok @circuit-breaker-manual-control
  Scenario: reset async not initialized ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerManualControlTests.Initialize_Twice_Ok @circuit-breaker-manual-control
  Scenario: initialize twice ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerManualControlTests.Initialize_DisposeRegistration_ShuldBeCancelled @circuit-breaker-manual-control
  Scenario: initialize dispose registration shuld be cancelled
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerManualControlTests.Initialize_Ok @circuit-breaker-manual-control
  Scenario: initialize ok
    When I execute this scenario

