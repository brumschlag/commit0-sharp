using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;

namespace Scrutor;
internal class ImplementationTypeSelector : IImplementationTypeSelector, ISelector
{
    public ImplementationTypeSelector(ITypeSourceSelector inner, ISet<Type> types)
    {
        throw new System.NotImplementedException();
    }

    private ITypeSourceSelector Inner { get; }
    private ISet<Type> Types { get; }
    private List<ISelector> Selectors { get; } = new();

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

#endregion
    void ISelector.Populate(IServiceCollection services, RegistrationStrategy? registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

    private IServiceTypeSelector AddSelector(ISet<Type> types)
    {
        throw new System.NotImplementedException();
    }

    private ISet<Type> GetNonAbstractClasses(bool publicOnly, bool includeCompilerGenerated)
    {
        throw new System.NotImplementedException();
    }
}