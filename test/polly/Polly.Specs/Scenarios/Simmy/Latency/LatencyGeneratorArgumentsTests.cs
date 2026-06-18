using Polly.Simmy.Latency;

namespace Polly.Specs.Scenarios.Simmy.Latency;

public static class LatencyGeneratorArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var args = new LatencyGeneratorArguments(context);

        // Assert
        args.Context.ShouldNotBeNull();
    }
}
