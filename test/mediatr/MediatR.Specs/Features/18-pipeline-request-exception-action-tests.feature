Feature: Pipeline RequestExceptionAction
  Behavior derived from hidden oracle test class RequestExceptionActionTests (Pipeline/RequestExceptionActionTests).

  @hidden-test:Pipeline/RequestExceptionActionTests.Should_run_all_exception_actions_that_match_base_type @request-exception-action
  Scenario: should run all exception actions that match base type
    When I execute this scenario

  @hidden-test:Pipeline/RequestExceptionActionTests.Should_run_matching_exception_actions_only_once @request-exception-action
  Scenario: should run matching exception actions only once
    When I execute this scenario

