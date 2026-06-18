using System;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor.Specs.Scenarios;

public class TestBase
{
    protected static ServiceProvider ConfigureProvider(Action<IServiceCollection> configure)
    {
        var services = new ServiceCollection();

        configure(services);

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });
    }
}
