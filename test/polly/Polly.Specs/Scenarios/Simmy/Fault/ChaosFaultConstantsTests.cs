using Polly.Simmy.Fault;

namespace Polly.Specs.Scenarios.Simmy.Fault;

public class ChaosFaultConstantsTests
{
    public void EnsureDefaults()
    {
        ChaosFaultConstants.DefaultName.ShouldBe("Chaos.Fault");
        ChaosFaultConstants.OnFaultInjectedEvent.ShouldBe("Chaos.OnFault");
    }
}
