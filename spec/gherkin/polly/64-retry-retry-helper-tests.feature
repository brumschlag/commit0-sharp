Feature: Retry RetryHelper
  Behavior derived from hidden oracle test class RetryHelperTests (Retry/RetryHelperTests).

  @hidden-test:Retry/RetryHelperTests.IsValidDelay_Ok @retry-helper
  Scenario: is valid delay ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.Constant_Ok @retry-helper
  Scenario: constant ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.Constant_Jitter_Ok @retry-helper
  Scenario: constant jitter ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.Linear_Ok @retry-helper
  Scenario: linear ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.Linear_Jitter_Ok @retry-helper
  Scenario: linear jitter ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.Exponential_Ok @retry-helper
  Scenario: exponential ok
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.MaxDelay_DelayLessThanMaxDelay_Respected @retry-helper
  Scenario: max delay delay less than max delay respected
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.GetRetryDelay_Overflow_ReturnsMaxTimeSpan @retry-helper
  Scenario: get retry delay overflow returns max time span
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.GetRetryDelay_OverflowWithMaxDelay_ReturnsMaxDelay @retry-helper
  Scenario: get retry delay overflow with max delay returns max delay
    When I execute this scenario

  @hidden-test:Retry/RetryHelperTests.ExponentialWithJitter_EnsureRandomness @retry-helper
  Scenario: exponential with jitter ensure randomness
    When I execute this scenario

