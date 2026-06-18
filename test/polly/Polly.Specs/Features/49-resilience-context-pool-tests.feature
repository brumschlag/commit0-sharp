Feature: ResilienceContextPool
  Behavior derived from hidden oracle test class ResilienceContextPoolTests (ResilienceContextPoolTests).

  @hidden-test:ResilienceContextPoolTests.Shared_NotNull @resilience-context-pool
  Scenario: shared not null
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Shared_SameInstance @resilience-context-pool
  Scenario: shared same instance
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_EnsureNotNull @resilience-context-pool
  Scenario: get ensure not null
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_EnsureDefaults @resilience-context-pool
  Scenario: get ensure defaults
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_CancellationToken_Ok @resilience-context-pool
  Scenario: get cancellation token ok
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_ContinueOnCapturedContextDefault_ShouldBeFalse @resilience-context-pool
  Scenario: get continue on captured context default should be false
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_ContinueOnCapturedContext_Ok @resilience-context-pool
  Scenario: get continue on captured context ok
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_OperationKeyContinueOnCapturedContext_Ok @resilience-context-pool
  Scenario: get operation key continue on captured context ok
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Get_EnsurePooled @resilience-context-pool
  Scenario: get ensure pooled
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Return_Null_Throws @resilience-context-pool
  Scenario: return null throws
    When I execute this scenario

  @hidden-test:ResilienceContextPoolTests.Return_EnsureDefaults @resilience-context-pool
  Scenario: return ensure defaults
    When I execute this scenario

