Feature: KeyedService
  Behavior derived from hidden oracle test class KeyedServiceTests (KeyedServiceTests).

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithStringKey @keyed-service
  Scenario: can register keyed service with string key
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithGenericAttribute @keyed-service
  Scenario: can register keyed service with generic attribute
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterMultipleKeyedServicesOnSameType @keyed-service
  Scenario: can register multiple keyed services on same type
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterMixedKeyedAndNonKeyedServices @keyed-service
  Scenario: can register mixed keyed and non keyed services
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanResolveKeyedServices @keyed-service
  Scenario: can resolve keyed services
    When I execute this scenario

  @hidden-test:KeyedServiceTests.KeyedServicesAreIsolatedFromNonKeyedServices @keyed-service
  Scenario: keyed services are isolated from non keyed services
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithObjectKey @keyed-service
  Scenario: can register keyed service with object key
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanResolveKeyedServiceWithObjectKey @keyed-service
  Scenario: can resolve keyed service with object key
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithEnumKey @keyed-service
  Scenario: can register keyed service with enum key
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithDifferentServiceTypes @keyed-service
  Scenario: can register keyed service with different service types
    When I execute this scenario

  @hidden-test:KeyedServiceTests.ThrowsWhenResolvingNonExistentKeyedService @keyed-service
  Scenario: throws when resolving non existent keyed service
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterKeyedServiceWithNullServiceType @keyed-service
  Scenario: can register keyed service with null service type
    When I execute this scenario

  @hidden-test:KeyedServiceTests.AllowsSameServiceTypeWithDifferentKeys @keyed-service
  Scenario: allows same service type with different keys
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanRegisterServiceWithNullKey @keyed-service
  Scenario: can register service with null key
    When I execute this scenario

  @hidden-test:KeyedServiceTests.CanResolveServiceWithNullKey @keyed-service
  Scenario: can resolve service with null key
    When I execute this scenario

