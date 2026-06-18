Feature: ResiliencePipeline
  Behavior derived from hidden oracle test class ResiliencePipelineTests (ResiliencePipelineTests).

  @hidden-test:ResiliencePipelineTests.DisposeAsync_NullPipeline_OK @resilience-pipeline
  Scenario: dispose async null pipeline o k
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.DisposeAsync_NullGenericPipeline_OK @resilience-pipeline
  Scenario: dispose async null generic pipeline o k
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.DisposeAsync_Reject_Throws @resilience-pipeline
  Scenario: dispose async reject throws
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.DisposeAsync_Allowed_Disposed @resilience-pipeline
  Scenario: dispose async allowed disposed
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.Null_Ok @resilience-pipeline
  Scenario: null ok
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.DebuggerProxy_Ok @resilience-pipeline
  Scenario: debugger proxy ok
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.Pool_IsSharedPool @resilience-pipeline
  Scenario: pool is shared pool
    When I execute this scenario

  @hidden-test:ResiliencePipelineTests.Pool_IsPool @resilience-pipeline
  Scenario: pool is pool
    When I execute this scenario

