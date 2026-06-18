Feature: CreateStream
  Behavior derived from hidden oracle test class CreateStreamTests (CreateStreamTests).

  @hidden-test:CreateStreamTests.Should_resolve_main_handler @create-stream
  Scenario: should resolve main handler
    When I execute this scenario

  @hidden-test:CreateStreamTests.Should_resolve_main_handler_via_dynamic_dispatch @create-stream
  Scenario: should resolve main handler via dynamic dispatch
    When I execute this scenario

  @hidden-test:CreateStreamTests.Should_resolve_main_handler_by_specific_interface @create-stream
  Scenario: should resolve main handler by specific interface
    When I execute this scenario

  @hidden-test:CreateStreamTests.Should_raise_execption_on_null_request @create-stream
  Scenario: should raise execption on null request
    When I execute this scenario

  @hidden-test:CreateStreamTests.Should_raise_execption_on_null_request_via_dynamic_dispatch @create-stream
  Scenario: should raise execption on null request via dynamic dispatch
    When I execute this scenario

