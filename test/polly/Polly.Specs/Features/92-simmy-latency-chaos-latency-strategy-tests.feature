Feature: Simmy Latency ChaosLatencyStrategy
  Behavior derived from hidden oracle test class ChaosLatencyStrategyTests (Simmy/Latency/ChaosLatencyStrategyTests).

  @hidden-test:Simmy/Latency/ChaosLatencyStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_latency @chaos-latency-strategy
  Scenario: given enabled and randomly within threshold should inject latency
    When I execute this scenario

  @hidden-test:Simmy/Latency/ChaosLatencyStrategyTests.Given_not_enabled_should_not_inject_latency @chaos-latency-strategy
  Scenario: given not enabled should not inject latency
    When I execute this scenario

  @hidden-test:Simmy/Latency/ChaosLatencyStrategyTests.Given_enabled_and_randomly_not_within_threshold_should_not_inject_latency @chaos-latency-strategy
  Scenario: given enabled and randomly not within threshold should not inject latency
    When I execute this scenario

  @hidden-test:Simmy/Latency/ChaosLatencyStrategyTests.Should_not_execute_user_delegate_when_it_was_cancelled_running_the_strategy @chaos-latency-strategy
  Scenario: should not execute user delegate when it was cancelled running the strategy
    When I execute this scenario

