Feature: IssuesTests CancellationTokenPropagation 3086
  Behavior derived from hidden oracle test class IssuesTests (Issues/IssuesTests.CancellationTokenPropagation_3086).

  @hidden-test:Issues/IssuesTests.Timeout_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: timeout caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.TimeoutThenRetry_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: timeout then retry caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.RetryThenTimeout_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: retry then timeout caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.NestedTimeouts_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: nested timeouts caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.Hedging_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: hedging caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.WithoutTokenSubstitution_CallerCancellation_ExceptionCarriesCallerToken_3086 @issues
  Scenario: without token substitution caller cancellation exception carries caller token 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.Timeout_RealTimeout_StillThrowsTimeoutRejectedException_3086 @issues
  Scenario: timeout real timeout still throws timeout rejected exception 3086
    When I execute this scenario

  @hidden-test:Issues/IssuesTests.Timeout_UnrelatedCancellation_ExceptionPreserved_3086 @issues
  Scenario: timeout unrelated cancellation exception preserved 3086
    When I execute this scenario

