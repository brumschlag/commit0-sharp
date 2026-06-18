Feature: Simmy Behavior ChaosBehaviorStrategy
  Behavior derived from hidden oracle test class ChaosBehaviorStrategyTests (Simmy/Behavior/ChaosBehaviorStrategyTests).

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Given_not_enabled_should_not_inject_behavior @chaos-behavior-strategy
  Scenario: given not enabled should not inject behavior
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_behavior @chaos-behavior-strategy
  Scenario: given enabled and randomly within threshold should inject behavior
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Given_enabled_and_randomly_within_threshold_ensure_on_behavior_injected_called @chaos-behavior-strategy
  Scenario: given enabled and randomly within threshold ensure on behavior injected called
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Given_enabled_and_randomly_not_within_threshold_should_not_inject_behavior @chaos-behavior-strategy
  Scenario: given enabled and randomly not within threshold should not inject behavior
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Should_inject_behavior_before_executing_user_delegate @chaos-behavior-strategy
  Scenario: should inject behavior before executing user delegate
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Should_not_execute_user_delegate_when_it_was_cancelled_running_the_injected_behavior @chaos-behavior-strategy
  Scenario: should not execute user delegate when it was cancelled running the injected behavior
    When I execute this scenario

  @hidden-test:Simmy/Behavior/ChaosBehaviorStrategyTests.Should_not_execute_user_delegate_when_it_was_cancelled_running_the_strategy @chaos-behavior-strategy
  Scenario: should not execute user delegate when it was cancelled running the strategy
    When I execute this scenario

