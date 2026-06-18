Feature: Registry ResiliencePipelineRegistry
  Behavior derived from hidden oracle test class ResiliencePipelineRegistryTests (Registry/ResiliencePipelineRegistryTests).

  @hidden-test:Registry/ResiliencePipelineRegistryTests.Ctor_Default_Ok @resilience-pipeline-registry
  Scenario: ctor default ok
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.Ctor_InvalidOptions_Throws @resilience-pipeline-registry
  Scenario: ctor invalid options throws
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.GetPipeline_BuilderMultiInstance_EnsureMultipleInstances @resilience-pipeline-registry
  Scenario: get pipeline builder multi instance ensure multiple instances
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.GetPipeline_GenericBuilderMultiInstance_EnsureMultipleInstances @resilience-pipeline-registry
  Scenario: get pipeline generic builder multi instance ensure multiple instances
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryAddBuilder_GetPipeline_EnsureCalled @resilience-pipeline-registry
  Scenario: try add builder get pipeline ensure called
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryAddBuilder_GenericGetPipeline_EnsureCalled @resilience-pipeline-registry
  Scenario: try add builder generic get pipeline ensure called
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryAddBuilder_EnsurePipelineKey @resilience-pipeline-registry
  Scenario: try add builder ensure pipeline key
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryAddBuilder_MultipleGeneric_EnsureDistinctInstances @resilience-pipeline-registry
  Scenario: try add builder multiple generic ensure distinct instances
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryAddBuilder_Generic_EnsurePipelineKey @resilience-pipeline-registry
  Scenario: try add builder generic ensure pipeline key
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryGet_NoBuilder_Null @resilience-pipeline-registry
  Scenario: try get no builder null
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.TryGet_GenericNoBuilder_Null @resilience-pipeline-registry
  Scenario: try get generic no builder null
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.EnableReloads_EnsureDisposedCallbackCalled @resilience-pipeline-registry
  Scenario: enable reloads ensure disposed callback called
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.EnableReloads_Generic_Ok @resilience-pipeline-registry
  Scenario: enable reloads generic ok
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.GetOrAddPipeline_Ok @resilience-pipeline-registry
  Scenario: get or add pipeline ok
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.GetOrAddPipeline_EnsureCorrectComponents @resilience-pipeline-registry
  Scenario: get or add pipeline ensure correct components
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.GetOrAddPipeline_Generic_Ok @resilience-pipeline-registry
  Scenario: get or add pipeline generic ok
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineRegistryTests.DisposePipeline_NotAllowed @resilience-pipeline-registry
  Scenario: dispose pipeline not allowed
    When I execute this scenario

