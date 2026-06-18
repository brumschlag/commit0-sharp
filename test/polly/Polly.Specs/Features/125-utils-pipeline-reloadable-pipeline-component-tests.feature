Feature: Utils Pipeline ReloadablePipelineComponent
  Behavior derived from hidden oracle test class ReloadablePipelineComponentTests (Utils/Pipeline/ReloadablePipelineComponentTests).

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.Ctor_Ok @reloadable-pipeline-component
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.DisposeAsync_ComponentDisposed @reloadable-pipeline-component
  Scenario: dispose async component disposed
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.ChangeTriggered_StrategyReloaded @reloadable-pipeline-component
  Scenario: change triggered strategy reloaded
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.ChangeTriggered_EnsureOldStrategyDisposed @reloadable-pipeline-component
  Scenario: change triggered ensure old strategy disposed
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.ChangeTriggered_FactoryError_LastStrategyUsedAndErrorReported @reloadable-pipeline-component
  Scenario: change triggered factory error last strategy used and error reported
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ReloadablePipelineComponentTests.DisposeError_EnsureReported @reloadable-pipeline-component
  Scenario: dispose error ensure reported
    When I execute this scenario

