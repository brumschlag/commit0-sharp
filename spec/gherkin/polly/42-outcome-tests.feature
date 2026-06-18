Feature: Outcome
  Behavior derived from hidden oracle test class OutcomeTests (OutcomeTests).

  @hidden-test:OutcomeTests.Ctor_Result_Ok @outcome
  Scenario: ctor result ok
    When I execute this scenario

  @hidden-test:OutcomeTests.Ctor_VoidResult_Ok @outcome
  Scenario: ctor void result ok
    When I execute this scenario

  @hidden-test:OutcomeTests.Ctor_Exception_Ok @outcome
  Scenario: ctor exception ok
    When I execute this scenario

  @hidden-test:OutcomeTests.ToString_NullResult_ShouldBeEmpty @outcome
  Scenario: to string null result should be empty
    When I execute this scenario

  @hidden-test:OutcomeTests.EnsureSuccess_Result @outcome
  Scenario: ensure success result
    When I execute this scenario

  @hidden-test:OutcomeTests.EnsureSuccess_Exception @outcome
  Scenario: ensure success exception
    When I execute this scenario

  @hidden-test:OutcomeTests.FromException_Throws_If_Null @outcome
  Scenario: from exception throws if null
    When I execute this scenario

  @hidden-test:OutcomeTests.FromExceptionAsValueTask_Throws_If_Null @outcome
  Scenario: from exception as value task throws if null
    When I execute this scenario

