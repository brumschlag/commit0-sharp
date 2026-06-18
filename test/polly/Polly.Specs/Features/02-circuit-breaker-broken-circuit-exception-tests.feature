Feature: CircuitBreaker BrokenCircuitException
  Behavior derived from hidden oracle test class BrokenCircuitExceptionTests (CircuitBreaker/BrokenCircuitExceptionTests).

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_Default_Ok @broken-circuit-exception
  Scenario: ctor default ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_Message_Ok @broken-circuit-exception
  Scenario: ctor message ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_RetryAfter_Ok @broken-circuit-exception
  Scenario: ctor retry after ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_Message_RetryAfter_Ok @broken-circuit-exception
  Scenario: ctor message retry after ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_Message_InnerException_Ok @broken-circuit-exception
  Scenario: ctor message inner exception ok
    When I execute this scenario

  @hidden-test:CircuitBreaker/BrokenCircuitExceptionTests.Ctor_Message_RetryAfter_InnerException_Ok @broken-circuit-exception
  Scenario: ctor message retry after inner exception ok
    When I execute this scenario

