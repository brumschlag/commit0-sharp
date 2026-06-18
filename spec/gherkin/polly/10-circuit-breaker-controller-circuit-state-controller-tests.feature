Feature: CircuitBreaker Controller CircuitStateController
  Behavior derived from hidden oracle test class CircuitStateControllerTests (CircuitBreaker/Controller/CircuitStateControllerTests).

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.Ctor_EnsureDefaults @circuit-state-controller
  Scenario: ctor ensure defaults
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.IsolateAsync_Ok @circuit-state-controller
  Scenario: isolate async ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.BreakAsync_Ok @circuit-state-controller
  Scenario: break async ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.Disposed_EnsureThrows @circuit-state-controller
  Scenario: disposed ensure throws
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionPreExecute_CircuitOpenedByValue @circuit-state-controller
  Scenario: on action pre execute circuit opened by value
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.HalfOpen_EnsureBreakDuration @circuit-state-controller
  Scenario: half open ensure break duration
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionPreExecute_CircuitOpenedByException @circuit-state-controller
  Scenario: on action pre execute circuit opened by exception
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionFailure_EnsureLock @circuit-state-controller
  Scenario: on action failure ensure lock
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionPreExecute_HalfOpen @circuit-state-controller
  Scenario: on action pre execute half open
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionFailureAsync_EnsureBreakDurationGeneration @circuit-state-controller
  Scenario: on action failure async ensure break duration generation
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.BreakDurationGenerator_EnsureHalfOpenAttempts @circuit-state-controller
  Scenario: break duration generator ensure half open attempts
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.OnActionFailureAsync_VoidResult_EnsureBreakingExceptionNotSet @circuit-state-controller
  Scenario: on action failure async void result ensure breaking exception not set
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.Flow_Closed_HalfOpen_Closed @circuit-state-controller
  Scenario: flow closed half open closed
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.Flow_Closed_HalfOpen_Open_HalfOpen_Closed @circuit-state-controller
  Scenario: flow closed half open open half open closed
    When I execute this scenario

  @hidden-test:CircuitBreaker/Controller/CircuitStateControllerTests.ExecuteScheduledTask_Async_Ok @circuit-state-controller
  Scenario: execute scheduled task async ok
    When I execute this scenario

