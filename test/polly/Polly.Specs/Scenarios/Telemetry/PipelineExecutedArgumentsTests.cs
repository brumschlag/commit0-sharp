using Polly.Telemetry;

namespace Polly.Specs.Scenarios.Telemetry;

public class PipelineExecutedArgumentsTests
{
    public void Ctor_Ok()
    {
        var args = new PipelineExecutedArguments(TimeSpan.MaxValue);
        args.Duration.ShouldBe(TimeSpan.MaxValue);
    }
}
