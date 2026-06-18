using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Scrutor;
internal class ImplementationTypeFilter : IImplementationTypeFilter
{
    public ImplementationTypeFilter(ISet<Type> types)
    {
        throw new System.NotImplementedException();
    }

    internal ISet<Type> Types { get; private set; }
    internal bool IncludeCompilerGeneratedTypes { get; private set; }

    public IImplementationTypeFilter AssignableTo<T>()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter AssignableTo(Type type)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter AssignableToAny(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter AssignableToAny(IEnumerable<Type> types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithAttribute<T>()
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithAttribute(Type attributeType)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithAttribute<T>(Func<T, bool> predicate)
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithoutAttribute<T>()
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithoutAttribute(Type attributeType)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter WithoutAttribute<T>(Func<T, bool> predicate)
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InNamespaceOf<T>()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InNamespaceOf(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InNamespaces(params string[] namespaces)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InExactNamespaceOf<T>()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InExactNamespaceOf(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InExactNamespaces(params string[] namespaces)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter InNamespaces(IEnumerable<string> namespaces)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter NotInNamespaceOf<T>()
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter NotInNamespaceOf(params Type[] types)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter NotInNamespaces(params string[] namespaces)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter NotInNamespaces(IEnumerable<string> namespaces)
    {
        throw new System.NotImplementedException();
    }

    public IImplementationTypeFilter Where(Func<Type, bool> predicate)
    {
        throw new System.NotImplementedException();
    }
}