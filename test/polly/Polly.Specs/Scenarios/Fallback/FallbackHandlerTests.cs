using Polly.Fallback;
namespace Polly.Specs.Scenarios.Fallback;

public class FallbackHandlerTests
{
    public async Task GenerateAction_Generic_Ok()
    {
        var handler = FallbackHelper.CreateHandler(_ => true, () => Outcome.FromResult("secondary"));
        var context = ResilienceContextPool.Shared.Get(TestCancellation.Token);
        var outcome = await handler.ActionGenerator(new FallbackActionArguments<string>(context, Outcome.FromResult("primary")))!;

        outcome.Result.ShouldBe("secondary");
    }
}
