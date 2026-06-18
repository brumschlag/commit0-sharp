Feature: Pipeline
  Behavior derived from hidden oracle test class PipelineTests (PipelineTests).

  @hidden-test:PipelineTests.Should_wrap_with_behavior @pipeline
  Scenario: should wrap with behavior
    When I execute this scenario

  @hidden-test:PipelineTests.Should_wrap_void_with_behavior @pipeline
  Scenario: should wrap void with behavior
    When I execute this scenario

  @hidden-test:PipelineTests.Should_wrap_generics_with_behavior @pipeline
  Scenario: should wrap generics with behavior
    When I execute this scenario

  @hidden-test:PipelineTests.Should_wrap_void_generics_with_behavior @pipeline
  Scenario: should wrap void generics with behavior
    When I execute this scenario

  @hidden-test:PipelineTests.Should_handle_constrained_generics @pipeline
  Scenario: should handle constrained generics
    When I execute this scenario

