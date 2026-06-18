using System.Threading.Tasks;
using Polly.Utils.Pipeline;

namespace Polly.Specs.Scenarios.Utils.Pipeline;

public class PipelineComponentTests
{
    public async Task Dispose_Ok()
    {
        PipelineComponent.Empty.ShouldNotBeNull();
        await PipelineComponent.Empty.DisposeAsync();
    }
}
