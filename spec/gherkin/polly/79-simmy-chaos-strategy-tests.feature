Feature: Simmy ChaosStrategy
  Behavior derived from hidden oracle test class ChaosStrategyTests (Simmy/ChaosStrategyTests).

  @hidden-test:Simmy/ChaosStrategyTests.InvalidCtor @chaos-strategy
  Scenario: invalid ctor
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTests.Ctor_Ok @chaos-strategy
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTests.Should_not_inject_chaos_when_it_was_cancelled_before_evaluating_strategy @chaos-strategy
  Scenario: should not inject chaos when it was cancelled before evaluating strategy
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTests.Should_not_inject_chaos_when_it_was_cancelled_on_enable_generator @chaos-strategy
  Scenario: should not inject chaos when it was cancelled on enable generator
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTests.Should_not_inject_chaos_when_it_was_cancelled_on_injection_rate_generator @chaos-strategy
  Scenario: should not inject chaos when it was cancelled on injection rate generator
    When I execute this scenario

  @hidden-test:Simmy/ChaosStrategyTests.Should_inject_chaos @chaos-strategy
  Scenario: should inject chaos
    When I execute this scenario

