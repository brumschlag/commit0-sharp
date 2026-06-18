using Polly.Simmy.Outcomes;

namespace Polly.Specs.Scenarios.Simmy.Outcomes;

public static class OnOutcomeInjectedArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);
        var outcome = 200;

        // Act
        var args = new OnOutcomeInjectedArguments<int>(context, new(outcome));

        // Assert
        args.Context.ShouldBe(context);
        args.Outcome.Result.ShouldBe(outcome);
    }
}
