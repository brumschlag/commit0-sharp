Feature: Exception
  Behavior derived from hidden oracle test class ExceptionTests (ExceptionTests).

  @hidden-test:ExceptionTests.Should_throw_for_send @exception
  Scenario: should throw for send
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_for_void_send @exception
  Scenario: should throw for void send
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_not_throw_for_publish @exception
  Scenario: should not throw for publish
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_for_async_send @exception
  Scenario: should throw for async send
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_for_async_void_send @exception
  Scenario: should throw for async void send
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_not_throw_for_async_publish @exception
  Scenario: should not throw for async publish
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_argument_exception_for_send_when_request_is_null @exception
  Scenario: should throw argument exception for send when request is null
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_argument_exception_for_void_send_when_request_is_null @exception
  Scenario: should throw argument exception for void send when request is null
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_argument_exception_for_publish_when_request_is_null @exception
  Scenario: should throw argument exception for publish when request is null
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_argument_exception_for_publish_when_request_is_null_object @exception
  Scenario: should throw argument exception for publish when request is null object
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_argument_exception_for_publish_when_request_is_not_notification @exception
  Scenario: should throw argument exception for publish when request is not notification
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_exception_for_non_generic_send_when_exception_occurs @exception
  Scenario: should throw exception for non generic send when exception occurs
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_exception_for_non_request_send @exception
  Scenario: should throw exception for non request send
    When I execute this scenario

  @hidden-test:ExceptionTests.Should_throw_exception_for_generic_send_when_exception_occurs @exception
  Scenario: should throw exception for generic send when exception occurs
    When I execute this scenario

