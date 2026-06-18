Feature: Hedging HedgingResilienceStrategy
  Behavior derived from hidden oracle test class HedgingResilienceStrategyTests (Hedging/HedgingResilienceStrategyTests).

  @hidden-test:Hedging/HedgingResilienceStrategyTests.Ctor_EnsureDefaults @hedging-resilience-strategy
  Scenario: ctor ensure defaults
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.Execute_CancellationRequested_Throws @hedging-resilience-strategy
  Scenario: execute cancellation requested throws
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecutePrimaryAndSecondary_EnsureAttemptReported @hedging-resilience-strategy
  Scenario: execute primary and secondary ensure attempt reported
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecutePrimary_Cancelled_SecondaryShouldBeExecuted @hedging-resilience-strategy
  Scenario: execute primary cancelled secondary should be executed
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.GetHedgingDelayAsync_NoGeneratorSet_EnsureCorrectValue @hedging-resilience-strategy
  Scenario: get hedging delay async no generator set ensure correct value
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_ShouldReturnAnyPossibleResult @hedging-resilience-strategy
  Scenario: execute async should return any possible result
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsurePrimaryContextFlows @hedging-resilience-strategy
  Scenario: execute async ensure primary context flows
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureHedgedTasksCancelled_Ok @hedging-resilience-strategy
  Scenario: execute async ensure hedged tasks cancelled ok
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsurePrimaryTaskCancelled_Ok @hedging-resilience-strategy
  Scenario: execute async ensure primary task cancelled ok
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureDiscardedResultDisposed @hedging-resilience-strategy
  Scenario: execute async ensure discarded result disposed
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EveryHedgedTaskShouldHaveDifferentContexts @hedging-resilience-strategy
  Scenario: execute async every hedged task should have different contexts
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureOriginalCancellationTokenRestored @hedging-resilience-strategy
  Scenario: execute async ensure original cancellation token restored
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_Primary_CustomPropertiesAvailable @hedging-resilience-strategy
  Scenario: execute async primary custom properties available
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_Secondary_CustomPropertiesAvailable @hedging-resilience-strategy
  Scenario: execute async secondary custom properties available
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_OnHedgingEventThrows_EnsureExceptionRethrown @hedging-resilience-strategy
  Scenario: execute async on hedging event throws ensure exception rethrown
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_CancellationLinking_Ok @hedging-resilience-strategy
  Scenario: execute async cancellation linking ok
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureBackgroundWorkInSuccessfulCallNotCancelled @hedging-resilience-strategy
  Scenario: execute async ensure background work in successful call not cancelled
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_ZeroHedgingDelay_EnsureAllTasksSpawnedAtOnce @hedging-resilience-strategy
  Scenario: execute async zero hedging delay ensure all tasks spawned at once
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_InfiniteHedgingDelay_EnsureNoConcurrentExecutions @hedging-resilience-strategy
  Scenario: execute async infinite hedging delay ensure no concurrent executions
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_ExceptionsHandled_ShouldThrowAnyException @hedging-resilience-strategy
  Scenario: execute async exceptions handled should throw any exception
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_ExceptionsHandled_ShouldThrowLastException @hedging-resilience-strategy
  Scenario: execute async exceptions handled should throw last exception
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_PrimaryExceptionNotHandled_Rethrow @hedging-resilience-strategy
  Scenario: execute async primary exception not handled rethrow
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_ExceptionsHandled_ShouldReturnLastResult @hedging-resilience-strategy
  Scenario: execute async exceptions handled should return last result
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureHedgingDelayGeneratorRespected @hedging-resilience-strategy
  Scenario: execute async ensure hedging delay generator respected
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureExceptionStackTracePreserved @hedging-resilience-strategy
  Scenario: execute async ensure exception stack trace preserved
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureOnHedgingCalled @hedging-resilience-strategy
  Scenario: execute async ensure on hedging called
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteAsync_EnsureOnHedgingTelemetry @hedging-resilience-strategy
  Scenario: execute async ensure on hedging telemetry
    When I execute this scenario

  @hidden-test:Hedging/HedgingResilienceStrategyTests.ExecuteCore_CallerCancellation_EnsureExceptionCarriesCallerToken @hedging-resilience-strategy
  Scenario: execute core caller cancellation ensure exception carries caller token
    When I execute this scenario

