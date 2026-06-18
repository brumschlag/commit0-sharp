using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Scrutor;
internal class ServiceTypeSelector : IServiceTypeSelector, ISelector
{
    public ServiceTypeSelector(IImplementationTypeSelector inner, ISet<Type> types)
    {
        throw new System.NotImplementedException();
    }

    private IImplementationTypeSelector Inner { get; }
    private ISet<Type> Types { get; }
    private List<ISelector> Selectors { get; } = [];
    private RegistrationStrategy? RegistrationStrategy { get; set; }

    public ILifetimeSelector AsSelf()
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector As<T>()
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector As(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector As(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsImplementedInterfaces()
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsImplementedInterfaces(Func<Type, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsSelfWithInterfaces()
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsSelfWithInterfaces(Func<Type, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsMatchingInterface()
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector AsMatchingInterface(Action<Type, IImplementationTypeFilter>? action)
    {
        throw new System.NotImplementedException();
    }

    public ILifetimeSelector As(Func<Type, IEnumerable<Type>> selector)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector UsingAttributes()
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector UsingRegistrationStrategy(RegistrationStrategy registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

#region Chain Methods
    public IImplementationTypeSelector FromEntryAssembly()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromApplicationDependencies()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromApplicationDependencies(Func<Assembly, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssemblyDependencies(Assembly assembly)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromDependencyContext(DependencyContext context)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromDependencyContext(DependencyContext context, Func<Assembly, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssemblyOf<T>()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssembliesOf(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssembliesOf(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssemblies(params Assembly[] assemblies)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssemblies(IEnumerable<Assembly> assemblies)
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector AddClasses()
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector AddClasses(bool publicOnly)
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector AddClasses(Action<IImplementationTypeFilter> action)
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector AddClasses(Action<IImplementationTypeFilter> action, bool publicOnly)
    {
        throw new System.NotImplementedException();
    }

#endregion
    internal void PropagateLifetime(Func<Type, ServiceLifetime> selectorFn)
    {
        throw new System.NotImplementedException();
    }

    internal void PropagateServiceKey(Func<Type, object?> selectorFn)
    {
        throw new System.NotImplementedException();
    }

    void ISelector.Populate(IServiceCollection services, RegistrationStrategy? registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> GetInterfaces(Type type)
    {
        throw new System.NotImplementedException();
    }

    private static bool ShouldRegister(Type serviceType, Type implementationType)
    {
        throw new System.NotImplementedException();
    }

    private ILifetimeSelector AddSelector(IEnumerable<TypeMap> types, IEnumerable<TypeFactoryMap> factories)
    {
        throw new System.NotImplementedException();
    }
}