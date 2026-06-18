using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Scrutor;
internal sealed class LifetimeSelector : ILifetimeSelector, ISelector
{
    public LifetimeSelector(ServiceTypeSelector inner, IEnumerable<TypeMap> typeMaps, IEnumerable<TypeFactoryMap> typeFactoryMaps)
    {
        throw new System.NotImplementedException();
    }

    private ServiceTypeSelector Inner { get; }
    private IEnumerable<TypeMap> TypeMaps { get; }
    private IEnumerable<TypeFactoryMap> TypeFactoryMaps { get; }
    public Func<Type, ServiceLifetime>? SelectorFn { get; set; }
    public Func<Type, object?>? ServiceKeySelectorFn { get; set; }

    public IImplementationTypeSelector WithSingletonLifetime()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector WithScopedLifetime()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector WithTransientLifetime()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector WithLifetime(ServiceLifetime lifetime)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector WithLifetime(Func<Type, ServiceLifetime> selector)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector WithServiceKey(object serviceKey)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector WithServiceKey(Func<Type, object?> selector)
    {
        throw new System.NotImplementedException();
    }

#region Chain Methods
    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromEntryAssembly()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromApplicationDependencies()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromApplicationDependencies(Func<Assembly, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssemblyDependencies(Assembly assembly)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromDependencyContext(DependencyContext context)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromDependencyContext(DependencyContext context, Func<Assembly, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssemblyOf<T>()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssembliesOf(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssembliesOf(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssemblies(params Assembly[] assemblies)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector FromAssemblies(IEnumerable<Assembly> assemblies)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IServiceTypeSelector AddClasses()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IServiceTypeSelector AddClasses(bool publicOnly)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IServiceTypeSelector AddClasses(Action<IImplementationTypeFilter> action)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IServiceTypeSelector AddClasses(Action<IImplementationTypeFilter> action, bool publicOnly)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsSelf()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector As<T>()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector As(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector As(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsImplementedInterfaces()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsImplementedInterfaces(Func<Type, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsSelfWithInterfaces()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsSelfWithInterfaces(Func<Type, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsMatchingInterface()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector AsMatchingInterface(Action<Type, IImplementationTypeFilter> action)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public ILifetimeSelector As(Func<Type, IEnumerable<Type>> selector)
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IImplementationTypeSelector UsingAttributes()
    {
        throw new System.NotImplementedException();
    }

    [ExcludeFromCodeCoverage]
    public IServiceTypeSelector UsingRegistrationStrategy(RegistrationStrategy registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

#endregion
    void ISelector.Populate(IServiceCollection services, RegistrationStrategy? strategy)
    {
        throw new System.NotImplementedException();
    }

    private ServiceLifetime GetOrAddLifetime(Dictionary<Type, ServiceLifetime> lifetimes, Type implementationType)
    {
        throw new System.NotImplementedException();
    }

    private object? GetOrAddServiceKey(Dictionary<Type, object?> serviceKeys, Type implementationType)
    {
        throw new System.NotImplementedException();
    }

    private static Func<IServiceProvider, object?, object> WrapImplementationFactory(Func<IServiceProvider, object> factory)
    {
        throw new System.NotImplementedException();
    }
}