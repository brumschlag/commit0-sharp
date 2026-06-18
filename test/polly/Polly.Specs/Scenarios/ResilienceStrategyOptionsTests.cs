namespace Polly.Specs.Scenarios;

public class ResilienceStrategyOptionsTests
{
    public void Ctor_EnsureDefaults()
    {
        var options = new TestResilienceStrategyOptions();

        options.Name.ShouldBeNull();
    }
}
