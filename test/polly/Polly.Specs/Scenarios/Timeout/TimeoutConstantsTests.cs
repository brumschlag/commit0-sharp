using Polly.Timeout;

namespace Polly.Specs.Scenarios.Timeout;

public class TimeoutConstantsTests
{
    public void EnsureDefaultValues() =>
        TimeoutConstants.OnTimeoutEvent.ShouldBe("OnTimeout");
}
