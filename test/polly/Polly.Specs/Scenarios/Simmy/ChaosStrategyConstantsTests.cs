using Polly.Simmy;

namespace Polly.Specs.Scenarios;

public class ChaosStrategyConstantsTests
{
    public void EnsureDefaults()
    {
        ChaosStrategyConstants.MinInjectionThreshold.ShouldBe(0d);
        ChaosStrategyConstants.MaxInjectionThreshold.ShouldBe(1d);
        ChaosStrategyConstants.DefaultInjectionRate.ShouldBe(0.001d);
        ChaosStrategyConstants.DefaultEnabled.ShouldBeTrue();
    }
}
