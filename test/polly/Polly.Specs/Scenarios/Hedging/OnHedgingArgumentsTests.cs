using Polly.Hedging;

namespace Polly.Specs.Scenarios.Hedging;

public static class OnHedgingArgumentsTests
{
    public static void Ctor_Ok()
    {
        // Arrange
        var cancellationToken = TestCancellation.Token;
        var primaryContext = ResilienceContextPool.Shared.Get(cancellationToken);
        var actionContext = ResilienceContextPool.Shared.Get(cancellationToken);

        // Act
        var args = new OnHedgingArguments<int>(primaryContext, actionContext, 1);

        // Assert
        args.PrimaryContext.ShouldBe(primaryContext);
        args.ActionContext.ShouldBe(actionContext);
        args.AttemptNumber.ShouldBe(1);
    }
}
