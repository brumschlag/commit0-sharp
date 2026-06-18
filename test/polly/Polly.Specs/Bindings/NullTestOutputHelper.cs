using Xunit.Abstractions;

namespace Polly.Specs.Bindings;

internal sealed class NullTestOutputHelper : ITestOutputHelper
{
    public static NullTestOutputHelper Instance { get; } = new();

    public void WriteLine(string message)
    {
    }

    public void WriteLine(string format, params object[] args)
    {
    }
}
