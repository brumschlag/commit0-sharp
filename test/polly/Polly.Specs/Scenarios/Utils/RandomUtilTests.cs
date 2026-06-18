using Polly.Utils;

namespace Polly.Specs.Scenarios.Utils;

public class RandomUtilTests
{
    public void NextDouble_Ok() => Should.NotThrow(RandomUtil.NextDouble);

    public void Next_Ok() => Should.NotThrow(() => RandomUtil.Next(42));
}
