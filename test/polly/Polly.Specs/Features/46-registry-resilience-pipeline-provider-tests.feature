Feature: Registry ResiliencePipelineProvider
  Behavior derived from hidden oracle test class ResiliencePipelineProviderTests (Registry/ResiliencePipelineProviderTests).

  @hidden-test:Registry/ResiliencePipelineProviderTests.Get_DoesNotExist_Throws @resilience-pipeline-provider
  Scenario: get does not exist throws
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineProviderTests.Get_GenericDoesNotExist_Throws @resilience-pipeline-provider
  Scenario: get generic does not exist throws
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineProviderTests.Get_Exist_Ok @resilience-pipeline-provider
  Scenario: get exist ok
    When I execute this scenario

  @hidden-test:Registry/ResiliencePipelineProviderTests.Get_GenericExist_Ok @resilience-pipeline-provider
  Scenario: get generic exist ok
    When I execute this scenario

