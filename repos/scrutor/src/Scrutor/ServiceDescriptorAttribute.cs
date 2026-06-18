using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;
[PublicAPI]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class ServiceDescriptorAttribute : Attribute
{
    public ServiceDescriptorAttribute() : this(null)
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(Type? serviceType) : this(serviceType, ServiceLifetime.Transient)
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(Type? serviceType, ServiceLifetime lifetime) : this(serviceType, lifetime, null)
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(Type? serviceType, ServiceLifetime lifetime, object? serviceKey)
    {
        throw new System.NotImplementedException();
    }

    public Type? ServiceType { get; }
    public ServiceLifetime Lifetime { get; }
    public object? ServiceKey { get; }

    public IEnumerable<Type> GetServiceTypes(Type fallbackType)
    {
        throw new System.NotImplementedException();
    }
}

[PublicAPI]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ServiceDescriptorAttribute<TService> : ServiceDescriptorAttribute
{
    public ServiceDescriptorAttribute() : base(typeof(TService))
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(ServiceLifetime lifetime) : base(typeof(TService), lifetime)
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(object? serviceKey) : base(typeof(TService), ServiceLifetime.Transient, serviceKey)
    {
        throw new System.NotImplementedException();
    }

    public ServiceDescriptorAttribute(ServiceLifetime lifetime, object? serviceKey) : base(typeof(TService), lifetime, serviceKey)
    {
        throw new System.NotImplementedException();
    }
}