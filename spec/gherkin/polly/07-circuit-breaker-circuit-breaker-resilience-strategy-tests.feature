Feature: CircuitBreaker CircuitBreakerResilienceStrategy
  Behavior derived from hidden oracle test class CircuitBreakerResilienceStrategyTests (CircuitBreaker/CircuitBreakerResilienceStrategyTests).

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Ctor_Ok @circuit-breaker-resilience-strategy
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Ctor_StateProvider_EnsureAttached @circuit-breaker-resilience-strategy
  Scenario: ctor state provider ensure attached
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Ctor_ManualControl_EnsureAttached @circuit-breaker-resilience-strategy
  Scenario: ctor manual control ensure attached
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Execute_HandledResult_OnFailureCalled @circuit-breaker-resilience-strategy
  Scenario: execute handled result on failure called
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Execute_UnhandledResult_OnActionSuccess @circuit-breaker-resilience-strategy
  Scenario: execute unhandled result on action success
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Execute_HandledException_OnFailureCalled @circuit-breaker-resilience-strategy
  Scenario: execute handled exception on failure called
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Execute_UnhandledException_OnActionSuccess @circuit-breaker-resilience-strategy
  Scenario: execute unhandled exception on action success
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.ExecuteOutcomeAsync_UnhandledException_OnActionSuccess @circuit-breaker-resilience-strategy
  Scenario: execute outcome async unhandled exception on action success
    When I execute this scenario

  @hidden-test:CircuitBreaker/CircuitBreakerResilienceStrategyTests.Execute_Ok @circuit-breaker-resilience-strategy
  Scenario: execute ok
    When I execute this scenario

