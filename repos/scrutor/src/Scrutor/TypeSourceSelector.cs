using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;

namespace Scrutor;
public class TypeSourceSelector : ITypeSourceSelector, ISelector
{
    private static Assembly EntryAssembly => Assembly.GetEntryAssembly() ?? throw new InvalidOperationException("Could not get entry assembly.");
    private List<ISelector> Selectors { get; } = [];

    /// <inheritdoc/>
    public IImplementationTypeSelector FromAssemblyOf<T>()
    {
        throw new System.NotImplementedException();
    }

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

    public IImplementationTypeSelector FromDependencyContext(DependencyContext context)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromDependencyContext(DependencyContext context, Func<Assembly, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeSelector FromAssemblyDependencies(Assembly assembly)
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

    public IServiceTypeSelector FromTypes(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IServiceTypeSelector FromTypes(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    public void Populate(IServiceCollection services, RegistrationStrategy? registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

    private IImplementationTypeSelector InternalFromAssembliesOf(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    private IImplementationTypeSelector InternalFromAssemblies(IEnumerable<Assembly> assemblies)
    {
        throw new System.NotImplementedException();
    }

    private static ISet<Assembly> LoadAssemblies(ISet<AssemblyName> assemblyNames)
    {
        throw new System.NotImplementedException();
    }

    private IImplementationTypeSelector AddSelector(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }
}