using Polly.Simmy;

namespace Polly.Specs.Scenarios.Simmy.Outcomes;

public static class InjectionRateGeneratorArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var args = new InjectionRateGeneratorArguments(context);

        // Assert
        args.Context.ShouldBe(context);
    }
}
