Feature: ResiliencePipelineTTests Sync
  Behavior derived from hidden oracle test class ResiliencePipelineTests (ResiliencePipelineTTests.Sync).

  @hidden-test:ResiliencePipelineTests.Execute_GenericStrategy_NullArgument_Throws @resilience-pipeline
  Scenario: execute generic strategy null argument throws
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.ExecuteAsync_GenericStrategy_NullArgument_Throws @resilience-pipeline
  Scenario: execute async generic strategy null argument throws
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.Execute_Strategy_NullArgument_Throws @resilience-pipeline
  Scenario: execute strategy null argument throws
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.ExecuteAsync_Strategy_NullArgument_Throws @resilience-pipeline
  Scenario: execute async strategy null argument throws
    When I execute this scenario

