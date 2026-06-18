Feature: CircuitBreaker CircuitBreakerStateProvider
  Behavior derived from hidden oracle test class CircuitBreakerStateProviderTests (CircuitBreaker/CircuitBreakerStateProviderTests).

  @hidden-test:CircuitBreaker/CircuitBreakerStateProviderTests.Ctor_Ok @circuit-breaker-state-provider
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerStateProviderTests.NotInitialized_EnsureDefaults @circuit-breaker-state-provider
  Scenario: not initialized ensure defaults
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerStateProviderTests.ResetAsync_NotInitialized_Throws @circuit-breaker-state-provider
  Scenario: reset async not initialized throws
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerStateProviderTests.Initialize_Twice_Throws @circuit-breaker-state-provider
  Scenario: initialize twice throws
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerStateProviderTests.Initialize_Ok @circuit-breaker-state-provider
  Scenario: initialize ok
    When I execute this scenario

