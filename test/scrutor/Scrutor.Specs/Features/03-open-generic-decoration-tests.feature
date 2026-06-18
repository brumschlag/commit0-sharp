Feature: OpenGenericDecoration
  Behavior derived from hidden oracle test class OpenGenericDecorationTests (OpenGenericDecorationTests).

  @hidden-test:OpenGenericDecorationTests.CanDecorateOpenGenericTypeBasedOnClass @open-generic-decoration
  Scenario: can decorate open generic type based on class
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.CanDecorateOpenGenericTypeBasedOnInterface @open-generic-decoration
  Scenario: can decorate open generic type based on interface
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.DecoratingNonRegisteredOpenGenericServiceThrows @open-generic-decoration
  Scenario: decorating non registered open generic service throws
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.CanDecorateOpenGenericTypeBasedOnGrandparentInterface @open-generic-decoration
  Scenario: can decorate open generic type based on grandparent interface
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.DecoratingOpenGenericTypeBasedOnGrandparentInterfaceDoesNotDecorateParentInterface @open-generic-decoration
  Scenario: decorating open generic type based on grandparent interface does not decorate parent interface
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.OpenGenericDecoratorsSkipOpenGenericServiceRegistrations @open-generic-decoration
  Scenario: open generic decorators skip open generic service registrations
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.OpenGenericDecoratorsCanBeConstrained @open-generic-decoration
  Scenario: open generic decorators can be constrained
    When I execute this scenario

  @hidden-test:OpenGenericDecorationTests.DecorationFunctionsDoSupportOpenGenericType @open-generic-decoration
  Scenario: decoration functions do support open generic type
    When I execute this scenario

