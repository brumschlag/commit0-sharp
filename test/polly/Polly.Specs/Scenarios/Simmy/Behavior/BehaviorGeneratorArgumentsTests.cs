using Polly.Simmy.Behavior;

namespace Polly.Specs.Scenarios.Simmy.Behavior;

public static class BehaviorGeneratorArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var args = new BehaviorGeneratorArguments(context);

        // Assert
        args.Context.ShouldBe(context);
    }
}
