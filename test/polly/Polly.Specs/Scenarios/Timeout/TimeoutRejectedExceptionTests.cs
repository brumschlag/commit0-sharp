using Polly.Timeout;

namespace Polly.Specs.Scenarios.Timeout;

public class TimeoutRejectedExceptionTests
{
    public void Ctor_Ok()
    {
        var delay = TimeSpan.FromSeconds(4);

        new TimeoutRejectedException().Message.ShouldBe("The operation didn't complete within the allowed timeout.");
        new TimeoutRejectedException("dummy").Message.ShouldBe("dummy");
        new TimeoutRejectedException("dummy", new InvalidOperationException()).Message.ShouldBe("dummy");
        new TimeoutRejectedException(delay).Timeout.ShouldBe(delay);
        new TimeoutRejectedException(delay).Message.ShouldBe("The operation didn't complete within the allowed timeout.");
        new TimeoutRejectedException("dummy", delay).Timeout.ShouldBe(delay);
        new TimeoutRejectedException("dummy", delay, new InvalidOperationException()).Timeout.ShouldBe(delay);
    }

#if NETFRAMEWORK
    public void BinaryDeserialization_Ok()
    {
        var timeout = TimeSpan.FromSeconds(4);

        var result = BinarySerializationUtil.SerializeAndDeserializeException(new TimeoutRejectedException(timeout));

        result.Timeout.ShouldBe(timeout);
    }
#endif
}
