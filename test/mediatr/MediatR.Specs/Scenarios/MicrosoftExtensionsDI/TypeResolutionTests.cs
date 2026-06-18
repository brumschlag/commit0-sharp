using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;

namespace MediatR.Specs.Scenarios.MicrosoftExtensionsDI;

using System;
using System.Linq;
using System.Reflection;
using MediatR.Pipeline;
using Shouldly;
using Xunit;

public class TypeResolutionTests
{
    private readonly IServiceProvider _provider;

    public TypeResolutionTests()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddFakeLogging();
        services.AddSingleton(new Logger());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(Ping)));
        _provider = services.BuildServiceProvider();
    }

    public void ShouldResolveMediator()
    {
        _provider.GetService<IMediator>().ShouldNotBeNull();
    }

    public void ShouldResolveSender()
    {
        _provider.GetService<ISender>().ShouldNotBeNull();
    }

    public void ShouldResolvePublisher()
    {
        _provider.GetService<IPublisher>().ShouldNotBeNull();
    }

    public void ShouldResolveRequestHandler()
    {
        _provider.GetService<IRequestHandler<Ping, Pong>>().ShouldNotBeNull();
    }

    public void ShouldResolveVoidRequestHandler()
    {
        _provider.GetService<IRequestHandler<Ding>>().ShouldNotBeNull();
    }

    public void ShouldResolveNotificationHandlers()
    {
        _provider.GetServices<INotificationHandler<Pinged>>().Count().ShouldBe(4);
    }

    public void ShouldNotThrowWithMissingEnumerables()
    {
        Should.NotThrow(() => _provider.GetRequiredService<IEnumerable<IRequestExceptionAction<int, Exception>>>());
    }

    public void ShouldResolveFirstDuplicateHandler()
    {
        _provider.GetService<IRequestHandler<DuplicateTest, string>>().ShouldNotBeNull();
        _provider.GetService<IRequestHandler<DuplicateTest, string>>()
            .ShouldBeAssignableTo<DuplicateHandler1>();
    }

    public void ShouldResolveIgnoreSecondDuplicateHandler()
    {
        _provider.GetServices<IRequestHandler<DuplicateTest, string>>().Count().ShouldBe(1);
    }

    public void ShouldHandleKeyedServices()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddFakeLogging();
        services.AddSingleton(new Logger());
        services.AddKeyedSingleton<string>("Foo", "Foo");
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(Ping)));
        var serviceProvider = services.BuildServiceProvider();

        var mediator = serviceProvider.GetRequiredService<IMediator>();
        
        mediator.ShouldNotBeNull();
    }
}
