namespace Polly.Specs.Scenarios;

public class ResiliencePropertyKeyTests
{
    public void Ctor_Ok()
    {
        var instance = new ResiliencePropertyKey<int>("dummy");

        instance.Key.ShouldBe("dummy");
        instance.ToString().ShouldBe("dummy");
    }

    public void Ctor_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new ResiliencePropertyKey<int>(null!));
}
