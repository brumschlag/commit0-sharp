using Polly.Simmy.Latency;

namespace Polly.Specs.Scenarios.Simmy.Latency;

public class ChaosLatencyConstantsTests
{
    public void EnsureDefaults()
    {
        ChaosLatencyConstants.DefaultName.ShouldBe("Chaos.Latency");
        ChaosLatencyConstants.OnLatencyInjectedEvent.ShouldBe("Chaos.OnLatency");
        ChaosLatencyConstants.DefaultLatency.ShouldBe(TimeSpan.FromSeconds(30));
    }
}
