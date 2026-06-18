Feature: ResilienceProperties
  Behavior derived from hidden oracle test class ResiliencePropertiesTests (ResiliencePropertiesTests).

  @hidden-test:ResiliencePropertiesTests.TryGetValue_Ok @resilience-properties
  Scenario: try get value ok
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.TryGetValue_ValueIsNull_Ok @resilience-properties
  Scenario: try get value value is null ok
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.TryGetValue_NotFound_Ok @resilience-properties
  Scenario: try get value not found ok
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.GetValue_Ok @resilience-properties
  Scenario: get value ok
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.GetValue_ValueIsNull_Ok @resilience-properties
  Scenario: get value value is null ok
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.GetValue_NotFound_EnsureDefault @resilience-properties
  Scenario: get value not found ensure default
    When I execute this scenario

  @hidden-test:ResiliencePropertiesTests.TryGetValue_IncorrectType_NotFound @resilience-properties
  Scenario: try get value incorrect type not found
    When I execute this scenario

