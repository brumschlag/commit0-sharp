using Polly.Simmy.Outcomes;

namespace Polly.Specs.Scenarios.Simmy.Outcomes;

public static class OutcomeGeneratorArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var args = new OutcomeGeneratorArguments(context);

        // Assert
        args.Context.ShouldNotBeNull();
    }
}
