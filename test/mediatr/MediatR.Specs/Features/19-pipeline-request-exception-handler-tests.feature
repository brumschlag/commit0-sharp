Feature: Pipeline RequestExceptionHandler
  Behavior derived from hidden oracle test class RequestExceptionHandlerTests (Pipeline/RequestExceptionHandlerTests).

  @hidden-test:Pipeline/RequestExceptionHandlerTests.Should_run_exception_handler_and_allow_for_exception_not_to_throw @request-exception-handler
  Scenario: should run exception handler and allow for exception not to throw
    When I execute this scenario

  @hidden-test:Pipeline/RequestExceptionHandlerTests.Should_run_exception_handler_and_allow_for_exception_to_be_still_thrown @request-exception-handler
  Scenario: should run exception handler and allow for exception to be still thrown
    When I execute this scenario

  @hidden-test:Pipeline/RequestExceptionHandlerTests.Should_run_exception_handler_and_unwrap_expections_thrown_in_the_handler @request-exception-handler
  Scenario: should run exception handler and unwrap expections thrown in the handler
    When I execute this scenario

  @hidden-test:Pipeline/RequestExceptionHandlerTests.Should_run_matching_exception_handlers_only_once @request-exception-handler
  Scenario: should run matching exception handlers only once
    When I execute this scenario

