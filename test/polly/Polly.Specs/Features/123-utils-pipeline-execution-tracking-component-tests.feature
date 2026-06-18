Feature: Utils Pipeline ExecutionTrackingComponent
  Behavior derived from hidden oracle test class ExecutionTrackingComponentTests (Utils/Pipeline/ExecutionTrackingComponentTests).

  @hidden-test:Utils/Pipeline/ExecutionTrackingComponentTests.DisposeAsync_PendingOperations_Delayed @execution-tracking-component
  Scenario: dispose async pending operations delayed
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ExecutionTrackingComponentTests.HasPendingExecutions_Ok @execution-tracking-component
  Scenario: has pending executions ok
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ExecutionTrackingComponentTests.DisposeAsync_Timeout_Ok @execution-tracking-component
  Scenario: dispose async timeout ok
    When I execute this scenario

  @hidden-test:Utils/Pipeline/ExecutionTrackingComponentTests.DisposeAsync_WhenRunningMultipleTasks_Ok @execution-tracking-component
  Scenario: dispose async when running multiple tasks ok
    When I execute this scenario

