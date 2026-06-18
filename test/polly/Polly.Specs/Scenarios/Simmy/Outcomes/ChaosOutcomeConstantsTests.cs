using Polly.Simmy.Outcomes;

namespace Polly.Specs.Scenarios.Simmy.Outcomes;

public class ChaosOutcomeConstantsTests
{
    public void EnsureDefaults()
    {
        ChaosOutcomeConstants.DefaultName.ShouldBe("Chaos.Outcome");
        ChaosOutcomeConstants.OnOutcomeInjectedEvent.ShouldBe("Chaos.OnOutcome");
    }
}
