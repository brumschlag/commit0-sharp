using Polly.Telemetry;

namespace Polly.Specs.Scenarios.Telemetry;

public class ExecutionAttemptArgumentsTests
{
    public void Ctor_Ok()
    {
        var args = new ExecutionAttemptArguments(99, TimeSpan.MaxValue, true);
        args.AttemptNumber.ShouldBe(99);
        args.Duration.ShouldBe(TimeSpan.MaxValue);
        args.Handled.ShouldBeTrue();
    }
}
