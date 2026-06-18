using Polly.Retry;

namespace Polly.Specs.Scenarios.Retry;

public static class RetryDelayGeneratorArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);

        // Act
        var args = new RetryDelayGeneratorArguments<int>(context, Outcome.FromResult(1), 2);

        // Assert
        args.Context.ShouldBe(context);
        args.Outcome.Result.ShouldBe(1);
        args.AttemptNumber.ShouldBe(2);
    }
}
