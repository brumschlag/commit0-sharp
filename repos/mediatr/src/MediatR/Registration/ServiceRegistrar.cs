using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using MediatR.Licensing;
using MediatR.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace MediatR.Registration;
public static class ServiceRegistrar
{
    private static int MaxGenericTypeParameters;
    private static int MaxTypesClosing;
    private static int MaxGenericTypeRegistrations;
    private static int RegistrationTimeout;
    public static void SetGenericRequestHandlerRegistrationLimitations(MediatRServiceConfiguration configuration)
    {
        throw new System.NotImplementedException();
    }

    public static void AddMediatRClassesWithTimeout(IServiceCollection services, MediatRServiceConfiguration configuration)
    {
        throw new System.NotImplementedException();
    }

    public static void AddMediatRClasses(IServiceCollection services, MediatRServiceConfiguration configuration, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    private static void ConnectImplementationsToTypesClosing(Type openRequestInterface, IServiceCollection services, IEnumerable<Assembly> assembliesToScan, bool addIfAlreadyExists, MediatRServiceConfiguration configuration, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    private static bool IsMatchingWithInterface(Type? handlerType, Type handlerInterface)
    {
        throw new System.NotImplementedException();
    }

    private static void AddConcretionsThatCouldBeClosed(Type @interface, List<Type> concretions, IServiceCollection services)
    {
        throw new System.NotImplementedException();
    }

    private static (Type Service, Type Implementation) GetConcreteRegistrationTypes(Type openRequestHandlerInterface, Type concreteGenericTRequest, Type openRequestHandlerImplementation)
    {
        throw new System.NotImplementedException();
    }

    private static List<Type>? GetConcreteRequestTypes(Type openRequestHandlerInterface, Type openRequestHandlerImplementation, IEnumerable<Assembly> assembliesToScan, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    // Method to generate combinations recursively
    public static List<List<Type>> GenerateCombinations(Type requestType, List<List<Type>> lists, int depth = 0, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    private static void AddAllConcretionsThatClose(Type openRequestInterface, List<Type> concretions, IServiceCollection services, IEnumerable<Assembly> assembliesToScan, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    internal static bool CouldCloseTo(this Type openConcretion, Type closedInterface)
    {
        throw new System.NotImplementedException();
    }

    private static bool CanBeCastTo(this Type pluggedType, Type pluginType)
    {
        throw new System.NotImplementedException();
    }

    private static bool IsOpenGeneric(this Type type)
    {
        throw new System.NotImplementedException();
    }

    internal static IEnumerable<Type> FindInterfacesThatClose(this Type pluggedType, Type templateType)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> FindInterfacesThatClosesCore(Type pluggedType, Type templateType)
    {
        throw new System.NotImplementedException();
    }

    private static bool IsConcrete(this Type type)
    {
        throw new System.NotImplementedException();
    }

    private static void Fill<T>(this IList<T> list, T value)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> GetLoadableDefinedTypes(this Assembly assembly)
    {
        throw new System.NotImplementedException();
    }

    private static bool HasNestedGenericResponseType(Type openBehaviorType)
    {
        throw new System.NotImplementedException();
    }

    private static bool TryMatchType(Type pattern, Type concrete, Dictionary<Type, Type> bindings)
    {
        throw new System.NotImplementedException();
    }

    private static void RegisterClosedBehaviorsFromAssemblies(Type openBehaviorType, IServiceCollection services, IEnumerable<Assembly> assemblies, ServiceLifetime lifetime)
    {
        throw new System.NotImplementedException();
    }

    public static void AddRequiredServices(IServiceCollection services, MediatRServiceConfiguration serviceConfiguration)
    {
        throw new System.NotImplementedException();
    }

    private static void RegisterBehaviorIfImplementationsExist(IServiceCollection services, Type behaviorType, Type subBehaviorType)
    {
        throw new System.NotImplementedException();
    }
}