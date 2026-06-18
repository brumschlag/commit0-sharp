Feature: Utils Pipeline CompositePipelineComponent
  Behavior derived from hidden oracle test class CompositePipelineComponentTests (Utils/Pipeline/CompositePipelineComponentTests).

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.Create_EnsureOriginalStrategiesPreserved @composite-pipeline-component
  Scenario: create ensure original strategies preserved
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.Create_EnsureExceptionsNotWrapped @composite-pipeline-component
  Scenario: create ensure exceptions not wrapped
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.Create_EnsurePipelineReusableAcrossDifferentPipelines @composite-pipeline-component
  Scenario: create ensure pipeline reusable across different pipelines
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.Create_Cancelled_EnsureNoExecution @composite-pipeline-component
  Scenario: create cancelled ensure no execution
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.Create_CancelledLater_EnsureNoExecution @composite-pipeline-component
  Scenario: create cancelled later ensure no execution
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.ExecutePipeline_EnsureTelemetryArgumentsReported @composite-pipeline-component
  Scenario: execute pipeline ensure telemetry arguments reported
    When I execute this scenario

  @hidden-test:Utils/Pipeline/CompositePipelineComponentTests.DisposeAsync_EnsureInnerComponentsDisposed @composite-pipeline-component
  Scenario: dispose async ensure inner components disposed
    When I execute this scenario

