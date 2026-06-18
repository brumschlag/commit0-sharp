using Microsoft.Extensions.DependencyInjection;

namespace MediatR.Specs.Scenarios.MicrosoftExtensionsDI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Shouldly;
using Xunit;

public class AssemblyResolutionTests
{
    private readonly IServiceProvider _provider;

    public AssemblyResolutionTests()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddFakeLogging();
        services.AddSingleton(new Logger());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Ping).Assembly);
            cfg.RegisterGenericHandlers = true;
        });
        _provider = services.BuildServiceProvider();
    }

    public void ShouldResolveMediator()
    {
        _provider.GetService<IMediator>().ShouldNotBeNull();
    }

    public void ShouldResolveRequestHandler()
    {
        _provider.GetService<IRequestHandler<Ping, Pong>>().ShouldNotBeNull();
    }

    public void ShouldResolveInternalHandler()
    {
        _provider.GetService<IRequestHandler<InternalPing>>().ShouldNotBeNull();
    }

    public void ShouldResolveNotificationHandlers()
    {
        _provider.GetServices<INotificationHandler<Pinged>>().Count().ShouldBe(4);
    }

    public void ShouldResolveStreamHandlers()
    {
        _provider.GetService<IStreamRequestHandler<StreamPing, Pong>>().ShouldNotBeNull();
    }

    public void ShouldRequireAtLeastOneAssembly()
    {
        var services = new ServiceCollection();

        Action registration = () => services.AddMediatR(_ => { });

        registration.ShouldThrow<ArgumentException>();
    }

    public void ShouldResolveGenericVoidRequestHandler()
    {
        _provider.GetService<IRequestHandler<OpenGenericVoidRequest<ConcreteTypeArgument>>>().ShouldNotBeNull();
    }

    public void ShouldResolveGenericReturnTypeRequestHandler()
    {
        _provider.GetService<IRequestHandler<OpenGenericReturnTypeRequest<ConcreteTypeArgument>, string>>().ShouldNotBeNull();
    }

    public void ShouldResolveGenericPingRequestHandler()
    {
        _provider.GetService<IRequestHandler<GenericPing<Pong>, Pong>>().ShouldNotBeNull();
    }

    public void ShouldResolveVoidGenericPingRequestHandler()
    {
        _provider.GetService<IRequestHandler<VoidGenericPing<Pong>>>().ShouldNotBeNull();
    }

    public void ShouldNotThrowWhenAssemblyThrowsReflectionTypeLoadException()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddFakeLogging();
        services.AddSingleton(new Logger());

        Action registration = () => services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(typeof(Ping).Assembly, new BrokenAssembly());
        });

        registration.ShouldNotThrow();

        var provider = services.BuildServiceProvider();
        provider.GetService<IRequestHandler<Ping, Pong>>().ShouldNotBeNull();
    }

    private class BrokenAssembly : Assembly
    {
        public override IEnumerable<TypeInfo> DefinedTypes =>
            throw new ReflectionTypeLoadException(
                new Type?[] { typeof(string), null, typeof(int) },
                new Exception?[] { null, new Exception("ByRef-like type cannot be loaded"), null });
    }
}
