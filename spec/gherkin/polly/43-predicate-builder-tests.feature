Feature: PredicateBuilder
  Behavior derived from hidden oracle test class PredicateBuilderTests (PredicateBuilderTests).

  @hidden-test:PredicateBuilderTests.Ctor_Ok @predicate-builder
  Scenario: ctor ok
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.CreatePredicate_NotConfigured_Throws @predicate-builder
  Scenario: create predicate not configured throws
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Operator_RetryStrategyOptions_Ok @predicate-builder
  Scenario: operator retry strategy options ok
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Operator_FallbackStrategyOptions_Ok @predicate-builder
  Scenario: operator fallback strategy options ok
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Operator_HedgingStrategyOptions_Ok @predicate-builder
  Scenario: operator hedging strategy options ok
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Operator_AdvancedCircuitBreakerStrategyOptions_Ok @predicate-builder
  Scenario: operator advanced circuit breaker strategy options ok
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Handle_Throws_If_Predicate_Null @predicate-builder
  Scenario: handle throws if predicate null
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.HandleInner_Throws_If_Predicate_Null @predicate-builder
  Scenario: handle inner throws if predicate null
    When I execute this scenario

  @hidden-test:PredicateBuilderTests.Operators_Throw_If_Builder_Null @predicate-builder
  Scenario: operators throw if builder null
    When I execute this scenario

