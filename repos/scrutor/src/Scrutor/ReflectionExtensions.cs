using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Internal;

namespace Scrutor;
internal static class ReflectionExtensions
{
    public static bool IsNonAbstractClass(this Type type, bool publicOnly, bool includeCompilerGenerated)
    {
        throw new System.NotImplementedException();
    }

    public static IEnumerable<Type> GetBaseTypes(this Type type)
    {
        throw new System.NotImplementedException();
    }

    public static bool IsInNamespace(this Type type, string @namespace)
    {
        throw new System.NotImplementedException();
    }

    public static bool IsInExactNamespace(this Type type, string @namespace)
    {
        throw new System.NotImplementedException();
    }

    public static bool HasAttribute(this Type type, Type attributeType)
    {
        throw new System.NotImplementedException();
    }

    public static bool HasAttribute<T>(this Type type)
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public static bool HasAttribute<T>(this Type type, Func<T, bool> predicate)
        where T : Attribute
    {
        throw new System.NotImplementedException();
    }

    public static bool IsBasedOn(this Type type, Type otherType)
    {
        throw new System.NotImplementedException();
    }

    private static bool IsAssignableToGenericTypeDefinition(this Type type, Type genericType)
    {
        throw new System.NotImplementedException();
    }

    public static IEnumerable<Type> FindMatchingInterface(this Type type, Action<Type, IImplementationTypeFilter>? action)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> GetImplementedInterfacesToMap(Type type)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> FilterMatchingGenericInterfaces(Type type)
    {
        throw new System.NotImplementedException();
    }

    private static bool GenericParametersMatch(IReadOnlyList<Type> parameters, IReadOnlyList<Type> interfaceArguments)
    {
        throw new System.NotImplementedException();
    }

    // Workaround for type load issues in .NET Framework
    public static IReadOnlyCollection<Type> GetLoadableTypes(this Assembly assembly)
    {
        throw new System.NotImplementedException();
    }

    public static string ToFriendlyName(this Type type)
    {
        throw new System.NotImplementedException();
    }

    public static bool IsOpenGeneric(this Type type)
    {
        throw new System.NotImplementedException();
    }

    public static bool HasMatchingGenericArity(this Type interfaceType, Type type)
    {
        throw new System.NotImplementedException();
    }

    public static bool HasCompatibleGenericArguments(this Type type, Type genericTypeDefinition)
    {
        throw new System.NotImplementedException();
    }

    public static Type GetRegistrationType(this Type interfaceType, Type type)
    {
        throw new System.NotImplementedException();
    }
}