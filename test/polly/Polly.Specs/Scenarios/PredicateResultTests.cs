namespace Polly.Specs.Scenarios;

public class PredicateResultTests
{
    public async Task True_Ok() =>
        (await PredicateResult.True()).ShouldBeTrue();

    public async Task False_Ok() =>
        (await PredicateResult.False()).ShouldBeFalse();
}
