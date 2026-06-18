using Polly.Simmy.Behavior;

namespace Polly.Specs.Scenarios.Simmy.Behavior;

public class ChaosBehaviorConstantsTests
{
    public void EnsureDefaults()
    {
        ChaosBehaviorConstants.DefaultName.ShouldBe("Chaos.Behavior");
        ChaosBehaviorConstants.OnBehaviorInjectedEvent.ShouldBe("Chaos.OnBehavior");
    }
}
