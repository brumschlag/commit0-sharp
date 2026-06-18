Feature: Simmy Fault ChaosFaultStrategy
  Behavior derived from hidden oracle test class ChaosFaultStrategyTests (Simmy/Fault/ChaosFaultStrategyTests).

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_not_enabled_should_not_inject_fault @chaos-fault-strategy
  Scenario: given not enabled should not inject fault
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_not_enabled_should_not_inject_fault_and_return_outcome @chaos-fault-strategy
  Scenario: given not enabled should not inject fault and return outcome
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_fault_instead_returning_outcome @chaos-fault-strategy
  Scenario: given enabled and randomly within threshold should inject fault instead returning outcome
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_enabled_and_randomly_within_threshold_should_inject_fault @chaos-fault-strategy
  Scenario: given enabled and randomly within threshold should inject fault
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_enabled_and_randomly_not_within_threshold_should_not_inject_fault @chaos-fault-strategy
  Scenario: given enabled and randomly not within threshold should not inject fault
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Given_enabled_and_randomly_within_threshold_should_not_inject_fault_when_exception_is_null @chaos-fault-strategy
  Scenario: given enabled and randomly within threshold should not inject fault when exception is null
    When I execute this scenario

  @hidden-test:Simmy/Fault/ChaosFaultStrategyTests.Should_not_execute_user_delegate_when_it_was_cancelled_running_the_strategy @chaos-fault-strategy
  Scenario: should not execute user delegate when it was cancelled running the strategy
    When I execute this scenario

