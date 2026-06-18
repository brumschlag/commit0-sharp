Feature: Scrutor library requirements
  Implement Scrutor to satisfy the visible Gherkin specification.
  These Gherkin scenarios are the visible specification for the Commit0-Sharp benchmark.
  Hidden xUnit tests in the oracle grade your implementation.

  Source documents:
    - scrutor.md (human-readable README)
    - 80 scenarios generated from hidden oracle tests
    - 2 examples extracted from the README

  @overview @scrutor
  Scenario: Agent implements Scrutor from Gherkin and spec
    Given the Scrutor skeleton implementation exists
    And Gherkin feature files describing expected behavior
    When I implement the library to satisfy the scenarios
    Then all hidden oracle tests should pass
