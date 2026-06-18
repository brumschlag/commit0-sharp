using Polly.CircuitBreaker;

namespace Polly.Specs.Scenarios.CircuitBreaker;

public static class OnCircuitHalfOpenedArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var target = new OnCircuitHalfOpenedArguments(context);

        // Assert
        target.Context.ShouldBe(context);
    }
}
