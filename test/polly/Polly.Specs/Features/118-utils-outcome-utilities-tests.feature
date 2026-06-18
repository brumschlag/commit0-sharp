Feature: Utils OutcomeUtilities
  Behavior derived from hidden oracle test class OutcomeUtilitiesTests (Utils/OutcomeUtilitiesTests).

  @hidden-test:Utils/OutcomeUtilitiesTests.WithCallerCancellation_CallerCancelled_DifferentToken_RewritesToCallerToken @outcome-utilities
  Scenario: with caller cancellation caller cancelled different token rewrites to caller token
    When I execute this scenario

  @hidden-test:Utils/OutcomeUtilitiesTests.WithCallerCancellation_CallerCancelled_SameToken_ReturnsOriginal @outcome-utilities
  Scenario: with caller cancellation caller cancelled same token returns original
    When I execute this scenario

  @hidden-test:Utils/OutcomeUtilitiesTests.WithCallerCancellation_CallerCancelled_NonCancellationException_ReturnsOriginal @outcome-utilities
  Scenario: with caller cancellation caller cancelled non cancellation exception returns original
    When I execute this scenario

  @hidden-test:Utils/OutcomeUtilitiesTests.WithCallerCancellation_CallerCancelled_SuccessOutcome_ReturnsOriginal @outcome-utilities
  Scenario: with caller cancellation caller cancelled success outcome returns original
    When I execute this scenario

  @hidden-test:Utils/OutcomeUtilitiesTests.WithCallerCancellation_CallerNotCancelled_ReturnsOriginal @outcome-utilities
  Scenario: with caller cancellation caller not cancelled returns original
    When I execute this scenario

