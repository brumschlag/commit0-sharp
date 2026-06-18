Feature: Scanning
  Behavior derived from hidden oracle test class ScanningTests (ScanningTests).

  @hidden-test:ScanningTests.Scan_TheseTypes @scanning
  Scenario: scan these types
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_None @scanning
  Scenario: using registration strategy none
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_SkipIfExists @scanning
  Scenario: using registration strategy skip if exists
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_ReplaceDefault @scanning
  Scenario: using registration strategy replace default
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_ReplaceServiceTypes @scanning
  Scenario: using registration strategy replace service types
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_ReplaceImplementationTypes @scanning
  Scenario: using registration strategy replace implementation types
    When I execute this scenario

  @hidden-test:ScanningTests.UsingRegistrationStrategy_Throw @scanning
  Scenario: using registration strategy throw
    When I execute this scenario

  @hidden-test:ScanningTests.CanFilterTypesToScan @scanning
  Scenario: can filter types to scan
    When I execute this scenario

  @hidden-test:ScanningTests.CanRegisterAsSpecificType @scanning
  Scenario: can register as specific type
    When I execute this scenario

  @hidden-test:ScanningTests.CanSpecifyLifetime @scanning
  Scenario: can specify lifetime
    When I execute this scenario

  @hidden-test:ScanningTests.LifetimeIsPropagatedToAllRegistrations @scanning
  Scenario: lifetime is propagated to all registrations
    When I execute this scenario

  @hidden-test:ScanningTests.CanRegisterGenericTypes @scanning
  Scenario: can register generic types
    When I execute this scenario

  @hidden-test:ScanningTests.CanRegisterFullyClosedGenericWithDifferentArityThanServiceType @scanning
  Scenario: can register fully closed generic with different arity than service type
    When I execute this scenario

  @hidden-test:ScanningTests.CanScanUsingAttributes @scanning
  Scenario: can scan using attributes
    When I execute this scenario

  @hidden-test:ScanningTests.CanFilterAttributeTypes @scanning
  Scenario: can filter attribute types
    When I execute this scenario

  @hidden-test:ScanningTests.CanFilterGenericAttributeTypes @scanning
  Scenario: can filter generic attribute types
    When I execute this scenario

  @hidden-test:ScanningTests.CanCreateDefault @scanning
  Scenario: can create default
    When I execute this scenario

  @hidden-test:ScanningTests.ThrowsOnWrongInheritance @scanning
  Scenario: throws on wrong inheritance
    When I execute this scenario

  @hidden-test:ScanningTests.ThrowsOnDuplicate @scanning
  Scenario: throws on duplicate
    When I execute this scenario

  @hidden-test:ScanningTests.ThrowsOnDuplicateWithMixedAttributes @scanning
  Scenario: throws on duplicate with mixed attributes
    When I execute this scenario

  @hidden-test:ScanningTests.CanHandleMultipleAttributes @scanning
  Scenario: can handle multiple attributes
    When I execute this scenario

  @hidden-test:ScanningTests.AutoRegisterAsMatchingInterface @scanning
  Scenario: auto register as matching interface
    When I execute this scenario

  @hidden-test:ScanningTests.AutoRegisterAsMatchingInterfaceSameNamespaceOnly @scanning
  Scenario: auto register as matching interface same namespace only
    When I execute this scenario

  @hidden-test:ScanningTests.ShouldRegisterOpenGenericTypes @scanning
  Scenario: should register open generic types
    When I execute this scenario

  @hidden-test:ScanningTests.ShouldNotIncludeCompilerGeneratedTypes @scanning
  Scenario: should not include compiler generated types
    When I execute this scenario

  @hidden-test:ScanningTests.ShouldNotRegisterTypesInSubNamespace @scanning
  Scenario: should not register types in sub namespace
    When I execute this scenario

  @hidden-test:ScanningTests.ScanShouldCreateSeparateRegistrationsPerInterface @scanning
  Scenario: scan should create separate registrations per interface
    When I execute this scenario

  @hidden-test:ScanningTests.AsSelfWithInterfacesShouldForwardRegistrationsToClass @scanning
  Scenario: as self with interfaces should forward registrations to class
    When I execute this scenario

  @hidden-test:ScanningTests.AsSelfWithInterfacesShouldCreateTrueSingletons @scanning
  Scenario: as self with interfaces should create true singletons
    When I execute this scenario

  @hidden-test:ScanningTests.AsSelfWithInterfacesShouldFilterInterfaces @scanning
  Scenario: as self with interfaces should filter interfaces
    When I execute this scenario

  @hidden-test:ScanningTests.AsSelfWithInterfacesHandlesOpenGenericTypes @scanning
  Scenario: as self with interfaces handles open generic types
    When I execute this scenario

  @hidden-test:ScanningTests.ShouldAllowOptInToCompilerGeneratedTypes @scanning
  Scenario: should allow opt in to compiler generated types
    When I execute this scenario

  @hidden-test:ScanningTests.CanRegisterWithServiceKey @scanning
  Scenario: can register with service key
    When I execute this scenario

  @hidden-test:ScanningTests.CanRegisterWithServiceKeySelector @scanning
  Scenario: can register with service key selector
    When I execute this scenario

  @hidden-test:ScanningTests.CanResolveKeyedServices @scanning
  Scenario: can resolve keyed services
    When I execute this scenario

