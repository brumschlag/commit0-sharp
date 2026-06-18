Feature: CircuitBreaker Health RollingHealthMetrics
  Behavior derived from hidden oracle test class RollingHealthMetricsTests (CircuitBreaker/Health/RollingHealthMetricsTests).

  @hidden-test:CircuitBreaker/Health/RollingHealthMetricsTests.Ctor_EnsureDefaults @rolling-health-metrics
  Scenario: ctor ensure defaults
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/RollingHealthMetricsTests.Increment_Ok @rolling-health-metrics
  Scenario: increment ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/RollingHealthMetricsTests.GetHealthInfo_EnsureWindowRespected @rolling-health-metrics
  Scenario: get health info ensure window respected
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/RollingHealthMetricsTests.GetHealthInfo_EnsureWindowCapacityRespected @rolling-health-metrics
  Scenario: get health info ensure window capacity respected
    When I execute this scenario

  @hidden-test:CircuitBreaker/Health/RollingHealthMetricsTests.Reset_Ok @rolling-health-metrics
  Scenario: reset ok
    When I execute this scenario

