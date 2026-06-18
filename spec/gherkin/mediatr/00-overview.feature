Feature: MediatR library requirements
  Implement MediatR to satisfy the visible Gherkin specification.
  These Gherkin scenarios are the visible specification for the Commit0-Sharp benchmark.
  Hidden xUnit tests in the oracle grade your implementation.

  Source documents:
    - mediatr.md (human-readable README)
    - 132 scenarios generated from hidden oracle tests
    - 1 examples extracted from the README

  @overview @mediatr
  Scenario: Agent implements MediatR from Gherkin and spec
    Given the MediatR skeleton implementation exists
    And Gherkin feature files describing expected behavior
    When I implement the library to satisfy the scenarios
    Then all hidden oracle tests should pass
