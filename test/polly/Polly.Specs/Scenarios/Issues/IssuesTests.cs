using Microsoft.Extensions.Time.Testing;

namespace Polly.Specs.Scenarios.Issues;

public partial class IssuesTests
{
    private FakeTimeProvider TimeProvider { get; } = new FakeTimeProvider();
}
