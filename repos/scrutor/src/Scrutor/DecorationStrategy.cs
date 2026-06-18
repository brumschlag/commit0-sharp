using System;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;
public abstract class DecorationStrategy
{
    protected DecorationStrategy(Type serviceType, string? serviceKey)
    {
        throw new System.NotImplementedException();
    }

    public Type ServiceType { get; }
    public string? ServiceKey { get; }

    public virtual bool CanDecorate(ServiceDescriptor descriptor)
    {
        throw new System.NotImplementedException();
    }

    protected abstract bool CanDecorate(Type serviceType);
    public abstract Func<IServiceProvider, object?, object> CreateDecorator(Type serviceType, string serviceKey);
    internal static DecorationStrategy WithType(Type serviceType, string? serviceKey, Type decoratorType)
    {
        throw new System.NotImplementedException();
    }

    internal static DecorationStrategy WithFactory(Type serviceType, string? serviceKey, Func<object, IServiceProvider, object> decoratorFactory)
    {
        throw new System.NotImplementedException();
    }

    protected static Func<IServiceProvider, object?, object> TypeDecorator(Type serviceType, string serviceKey, Type decoratorType)
    {
        throw new System.NotImplementedException();
    }

    protected static Func<IServiceProvider, object?, object> FactoryDecorator(Type serviceType, string serviceKey, Func<object, IServiceProvider, object> decoratorFactory)
    {
        throw new System.NotImplementedException();
    }

    private static DecorationStrategy Create(Type serviceType, string? serviceKey, Type? decoratorType, Func<object, IServiceProvider, object>? decoratorFactory)
    {
        throw new System.NotImplementedException();
    }
}