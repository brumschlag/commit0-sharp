Feature: Hedging Controller TaskExecution
  Behavior derived from hidden oracle test class TaskExecutionTests (Hedging/Controller/TaskExecutionTests).

  @hidden-test:Hedging/Controller/TaskExecutionTests.Initialize_PrimaryCallbackThrows_EnsureExceptionHandled @task-execution
  Scenario: initialize primary callback throws ensure exception handled
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.Initialize_SecondaryWhenTaskGeneratorReturnsNull_Ok @task-execution
  Scenario: initialize secondary when task generator returns null ok
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.Cancel_Accepted_NoEffect @task-execution
  Scenario: cancel accepted no effect
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.Cancel_NotAccepted_Cancelled @task-execution
  Scenario: cancel not accepted cancelled
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.Initialize_SecondaryWhenTaskGeneratorThrows_EnsureOutcome @task-execution
  Scenario: initialize secondary when task generator throws ensure outcome
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.Initialize_ExecutionTaskDoesNotThrows @task-execution
  Scenario: initialize execution task does not throws
    When I execute this scenario

  @hidden-test:Hedging/Controller/TaskExecutionTests.AcceptOutcome_NotInitialized_Throws @task-execution
  Scenario: accept outcome not initialized throws
    When I execute this scenario

