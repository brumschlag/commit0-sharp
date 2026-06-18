using Polly.Telemetry;

namespace Polly.Specs.Scenarios.Telemetry;

public class ResilienceEventTests
{
    public void Ctor_Ok()
    {
        var ev = new ResilienceEvent(ResilienceEventSeverity.Warning, "A");

        ev.ToString().ShouldBe("A");
        ev.Severity.ShouldBe(ResilienceEventSeverity.Warning);
    }
}
