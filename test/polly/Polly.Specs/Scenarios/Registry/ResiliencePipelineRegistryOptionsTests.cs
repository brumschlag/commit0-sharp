using Polly.Registry;

namespace Polly.Specs.Scenarios.Registry;

public class ResiliencePipelineRegistryOptionsTests
{
    public void Ctor_EnsureDefaults()
    {
        ResiliencePipelineRegistryOptions<object> options = new();

        options.InstanceNameFormatter.ShouldBeNull();

        options.BuilderNameFormatter.ShouldNotBeNull();
        options.BuilderNameFormatter(null!).ShouldBe("");
        options.BuilderNameFormatter("ABC").ShouldBe("ABC");
    }
}
