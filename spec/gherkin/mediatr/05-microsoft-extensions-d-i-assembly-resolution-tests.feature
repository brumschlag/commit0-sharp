Feature: MicrosoftExtensionsDI AssemblyResolution
  Behavior derived from hidden oracle test class AssemblyResolutionTests (MicrosoftExtensionsDI/AssemblyResolutionTests).

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveMediator @assembly-resolution
  Scenario: should resolve mediator
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveRequestHandler @assembly-resolution
  Scenario: should resolve request handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveInternalHandler @assembly-resolution
  Scenario: should resolve internal handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveNotificationHandlers @assembly-resolution
  Scenario: should resolve notification handlers
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveStreamHandlers @assembly-resolution
  Scenario: should resolve stream handlers
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldRequireAtLeastOneAssembly @assembly-resolution
  Scenario: should require at least one assembly
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveGenericVoidRequestHandler @assembly-resolution
  Scenario: should resolve generic void request handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveGenericReturnTypeRequestHandler @assembly-resolution
  Scenario: should resolve generic return type request handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveGenericPingRequestHandler @assembly-resolution
  Scenario: should resolve generic ping request handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldResolveVoidGenericPingRequestHandler @assembly-resolution
  Scenario: should resolve void generic ping request handler
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/AssemblyResolutionTests.ShouldNotThrowWhenAssemblyThrowsReflectionTypeLoadException @assembly-resolution
  Scenario: should not throw when assembly throws reflection type load exception
    When I execute this scenario

