Feature: Utils ObjectPool
  Behavior derived from hidden oracle test class ObjectPoolTests (Utils/ObjectPoolTests).

  @hidden-test:Utils/ObjectPoolTests.GetAnd_ReturnObject_SameInstance @object-pool
  Scenario: get and return object same instance
    When I execute this scenario

  @hidden-test:Utils/ObjectPoolTests.MaxCapacity_Ok @object-pool
  Scenario: max capacity ok
    When I execute this scenario

  @hidden-test:Utils/ObjectPoolTests.MaxCapacity_Respected @object-pool
  Scenario: max capacity respected
    When I execute this scenario

  @hidden-test:Utils/ObjectPoolTests.MaxCapacityOverflow_Respected @object-pool
  Scenario: max capacity overflow respected
    When I execute this scenario

  @hidden-test:Utils/ObjectPoolTests.CreatedByPolicy @object-pool
  Scenario: created by policy
    When I execute this scenario

  @hidden-test:Utils/ObjectPoolTests.Return_RejectedByPolicy @object-pool
  Scenario: return rejected by policy
    When I execute this scenario

