Feature: Publish
  Behavior derived from hidden oracle test class PublishTests (PublishTests).

  @hidden-test:PublishTests.Should_resolve_main_handler @publish
  Scenario: should resolve main handler
    When I execute this scenario

  @hidden-test:PublishTests.Should_resolve_main_handler_when_object_is_passed @publish
  Scenario: should resolve main handler when object is passed
    When I execute this scenario

  @hidden-test:PublishTests.Should_override_with_sequential_firing @publish
  Scenario: should override with sequential firing
    When I execute this scenario

  @hidden-test:PublishTests.Should_override_with_sequential_firing_through_injection @publish
  Scenario: should override with sequential firing through injection
    When I execute this scenario

  @hidden-test:PublishTests.Should_resolve_handlers_given_interface @publish
  Scenario: should resolve handlers given interface
    When I execute this scenario

  @hidden-test:PublishTests.Should_resolve_main_handler_by_specific_interface @publish
  Scenario: should resolve main handler by specific interface
    When I execute this scenario

