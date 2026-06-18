Feature: Send
  Behavior derived from hidden oracle test class SendTests (SendTests).

  @hidden-test:SendTests.Should_resolve_main_handler @send
  Scenario: should resolve main handler
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_main_void_handler @send
  Scenario: should resolve main void handler
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_main_handler_via_dynamic_dispatch @send
  Scenario: should resolve main handler via dynamic dispatch
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_main_void_handler_via_dynamic_dispatch @send
  Scenario: should resolve main void handler via dynamic dispatch
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_main_handler_by_specific_interface @send
  Scenario: should resolve main handler by specific interface
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_main_handler_by_given_interface @send
  Scenario: should resolve main handler by given interface
    When I execute this scenario

  @hidden-test:SendTests.Should_raise_execption_on_null_request @send
  Scenario: should raise execption on null request
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_generic_handler @send
  Scenario: should resolve generic handler
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_generic_void_handler @send
  Scenario: should resolve generic void handler
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_multiple_type_parameter_generic_handler @send
  Scenario: should resolve multiple type parameter generic handler
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_closed_handler_if_defined @send
  Scenario: should resolve closed handler if defined
    When I execute this scenario

  @hidden-test:SendTests.Should_resolve_open_handler_if_not_defined @send
  Scenario: should resolve open handler if not defined
    When I execute this scenario

  @hidden-test:SendTests.TimeoutBehavior_Void_Should_Cancel_Long_Running_Task_And_Throw_Exception @send
  Scenario: timeout behavior void should cancel long running task and throw exception
    When I execute this scenario

  @hidden-test:SendTests.TimeoutBehavior_NonVoid_Should_Cancel_Long_Running_Task_And_Throw_Exception @send
  Scenario: timeout behavior non void should cancel long running task and throw exception
    When I execute this scenario

