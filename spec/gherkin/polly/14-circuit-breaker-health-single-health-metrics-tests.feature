Feature: CircuitBreaker Health SingleHealthMetrics
  Behavior derived from hidden oracle test class SingleHealthMetricsTests (CircuitBreaker/Health/SingleHealthMetricsTests).

  @hidden-test:CircuitBreaker/Health/SingleHealthMetricsTests.Ctor_EnsureDefaults @single-health-metrics
  Scenario: ctor ensure defaults
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/SingleHealthMetricsTests.Increment_Ok @single-health-metrics
  Scenario: increment ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/SingleHealthMetricsTests.Reset_Ok @single-health-metrics
  Scenario: reset ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/SingleHealthMetricsTests.SamplingDurationRespected_Ok @single-health-metrics
  Scenario: sampling duration respected ok
    When I execute this scenario

