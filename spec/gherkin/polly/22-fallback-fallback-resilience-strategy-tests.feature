Feature: Fallback FallbackResilienceStrategy
  Behavior derived from hidden oracle test class FallbackResilienceStrategyTests (Fallback/FallbackResilienceStrategyTests).

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Ctor_Ok @fallback-resilience-strategy
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Handle_Result_Ok @fallback-resilience-strategy
  Scenario: handle result ok
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Handle_Result_FallbackActionThrows @fallback-resilience-strategy
  Scenario: handle result fallback action throws
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Handle_Exception_Ok @fallback-resilience-strategy
  Scenario: handle exception ok
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Handle_UnhandledException_Ok @fallback-resilience-strategy
  Scenario: handle unhandled exception ok
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.Handle_UnhandledResult_Ok @fallback-resilience-strategy
  Scenario: handle unhandled result ok
    When I execute this scenario

  @hidden-test:Fallback/FallbackResilienceStrategyTests.ExecuteOutcomeAsync_UnhandledException_Ok @fallback-resilience-strategy
  Scenario: execute outcome async unhandled exception ok
    When I execute this scenario

