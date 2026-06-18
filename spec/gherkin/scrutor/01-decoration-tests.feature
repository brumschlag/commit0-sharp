Feature: Decoration
  Behavior derived from hidden oracle test class DecorationTests (DecorationTests).

  @hidden-test:DecorationTests.CanDecorateType @decoration
  Scenario: can decorate type
    When I execute this scenario

  @hidden-test:DecorationTests.CanDecorateMultipleLevels @decoration
  Scenario: can decorate multiple levels
    When I execute this scenario

  @hidden-test:DecorationTests.CanDecorateMultipleLevelsAndReturnDecoratedServiceHandles @decoration
  Scenario: can decorate multiple levels and return decorated service handles
    When I execute this scenario

  @hidden-test:DecorationTests.CanDecorateDifferentServices @decoration
  Scenario: can decorate different services
    When I execute this scenario

  @hidden-test:DecorationTests.CanDecorateDifferentServicesAndReturnDecoratedServiceHandles @decoration
  Scenario: can decorate different services and return decorated service handles
    When I execute this scenario

  @hidden-test:DecorationTests.ShouldAddServiceKeyToExistingServiceDescriptor @decoration
  Scenario: should add service key to existing service descriptor
    When I execute this scenario

  @hidden-test:DecorationTests.ShouldNotDecorateKeyedServiceWithNonKeyedDecorator @decoration
  Scenario: should not decorate keyed service with non keyed decorator
    When I execute this scenario

  @hidden-test:DecorationTests.CanDecorateExistingInstance @decoration
  Scenario: can decorate existing instance
    When I execute this scenario

  @hidden-test:DecorationTests.CanInjectServicesIntoDecoratedType @decoration
  Scenario: can inject services into decorated type
    When I execute this scenario

  @hidden-test:DecorationTests.CanInjectServicesIntoDecoratingType @decoration
  Scenario: can inject services into decorating type
    When I execute this scenario

  @hidden-test:DecorationTests.DisposableServicesAreDisposed @decoration
  Scenario: disposable services are disposed
    When I execute this scenario

  @hidden-test:DecorationTests.ServicesWithSameServiceTypeAreOnlyDecoratedOnce @decoration
  Scenario: services with same service type are only decorated once
    When I execute this scenario

  @hidden-test:DecorationTests.Issue148_Decorate_IsAbleToDecorateConcreateTypes @decoration
  Scenario: issue148 decorate is able to decorate concreate types
    When I execute this scenario

  @hidden-test:DecorationTests.Issue235_Decorate_IsAbleToDecorateClassesThatTheirConstructorDoesNotContainTheDecoratedTypeDirectly @decoration
  Scenario: issue235 decorate is able to decorate classes that their constructor does not contain the decorated type directly
    When I execute this scenario

  @hidden-test:DecorationTests.DecorationFunctionsDoDecorateRegisteredService @decoration
  Scenario: decoration functions do decorate registered service
    When I execute this scenario

  @hidden-test:DecorationTests.DecorationFunctionsProvideScopedServiceProvider @decoration
  Scenario: decoration functions provide scoped service provider
    When I execute this scenario

  @hidden-test:DecorationTests.DecorateThrowsDecorationExceptionWhenNoTypeRegistered @decoration
  Scenario: decorate throws decoration exception when no type registered
    When I execute this scenario

  @hidden-test:DecorationTests.TryDecorateReturnsBoolResult @decoration
  Scenario: try decorate returns bool result
    When I execute this scenario

  @hidden-test:DecorationTests.DecoratedTransientServiceRetainsScope @decoration
  Scenario: decorated transient service retains scope
    When I execute this scenario

  @hidden-test:DecorationTests.DecoratedScopedServiceRetainsScope @decoration
  Scenario: decorated scoped service retains scope
    When I execute this scenario

  @hidden-test:DecorationTests.DecoratedSingletonServiceRetainsScope @decoration
  Scenario: decorated singleton service retains scope
    When I execute this scenario

  @hidden-test:DecorationTests.DependentServicesRetainTheirOwnScope @decoration
  Scenario: dependent services retain their own scope
    When I execute this scenario

