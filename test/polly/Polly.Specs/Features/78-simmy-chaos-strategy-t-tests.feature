Feature: Simmy ChaosStrategyT
  Behavior derived from hidden oracle test class ChaosStrategyTTests (Simmy/ChaosStrategyTTests).

  @hidden-test:Simmy/ChaosStrategyTTests.InvalidCtor @chaos-strategy-t
  Scenario: invalid ctor
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTTests.Ctor_Ok @chaos-strategy-t
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTTests.Should_not_inject_chaos_when_it_was_cancelled_before_evaluating_strategy @chaos-strategy-t
  Scenario: should not inject chaos when it was cancelled before evaluating strategy
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTTests.Should_not_inject_chaos_when_it_was_cancelled_on_enable_generator @chaos-strategy-t
  Scenario: should not inject chaos when it was cancelled on enable generator
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTTests.Should_not_inject_chaos_when_it_was_cancelled_on_injection_rate_generator @chaos-strategy-t
  Scenario: should not inject chaos when it was cancelled on injection rate generator
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTTests.Should_inject_chaos @chaos-strategy-t
  Scenario: should inject chaos
    When I execute this scenario

