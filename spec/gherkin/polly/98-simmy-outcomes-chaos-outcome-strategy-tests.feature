Feature: Simmy Outcomes ChaosOutcomeStrategy
  Behavior derived from hidden oracle test class ChaosOutcomeStrategyTests (Simmy/Outcomes/ChaosOutcomeStrategyTests).

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_not_enabled_should_not_inject_result @chaos-outcome-strategy
  Scenario: given not enabled should not inject result
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_result @chaos-outcome-strategy
  Scenario: given enabled and randomly within threshold should inject result
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_enabled_and_randomly_not_within_threshold_should_not_inject_result @chaos-outcome-strategy
  Scenario: given enabled and randomly not within threshold should not inject result
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_result_if_it_is_null @chaos-outcome-strategy
  Scenario: given enabled and randomly within threshold should inject result if it is null
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_enabled_and_randomly_within_threshold_should_not_inject_if_generator_returns_null @chaos-outcome-strategy
  Scenario: given enabled and randomly within threshold should not inject if generator returns null
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_exception @chaos-outcome-strategy
  Scenario: given enabled and randomly within threshold should inject exception
    When I execute this scenario

  @hidden-test:Simmy/Outcomes/ChaosOutcomeStrategyTests.Should_not_execute_user_delegate_when_it_was_cancelled_running_the_strategy @chaos-outcome-strategy
  Scenario: should not execute user delegate when it was cancelled running the strategy
    When I execute this scenario

