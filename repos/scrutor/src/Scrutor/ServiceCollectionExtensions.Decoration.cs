using Scrutor;
using System;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using System.Collections.Generic;

// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;
[PublicAPI]
public static partial class ServiceCollectionExtensions
{
    private const string DecoratedServiceKeySuffix = "+Decorated";
    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the specified type <typeparamref name = "TDecorator"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <exception cref = "DecorationException">If no service of the type <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If the <paramref name = "services"/> argument is <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService, TDecorator>(this IServiceCollection services)
        where TDecorator : TService
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the specified type <typeparamref name = "TDecorator"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <exception cref = "ArgumentNullException">If the <paramref name = "services"/> argument is <c>null</c>.</exception>
    public static bool TryDecorate<TService, TDecorator>(this IServiceCollection services)
        where TDecorator : TService
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the specified <paramref name = "decoratorType"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decoratorType">The type to decorate existing services with.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decoratorType"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Type decoratorType)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the specified <paramref name = "decoratorType"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decoratorType">The type to decorate existing services with.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decoratorType"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Type decoratorType)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "DecorationException">If no service of <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService>(this IServiceCollection services, Func<TService, TService> decorator)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate<TService>(this IServiceCollection services, Func<TService, TService> decorator)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "DecorationException">If no service of <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService>(this IServiceCollection services, Func<TService, IServiceProvider, TService> decorator)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate<TService>(this IServiceCollection services, Func<TService, IServiceProvider, TService> decorator)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Func<object, object> decorator)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Func<object, object> decorator)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Func<object, IServiceProvider, object> decorator)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Func<object, IServiceProvider, object> decorator)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services using the specified <paramref name = "strategy"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "strategy">The strategy for decorating services.</param>
    /// <exception cref = "DecorationException">If no registered service matched the specified <paramref name = "strategy"/>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, DecorationStrategy strategy)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services using the specified <paramref name = "strategy"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "strategy">The strategy for decorating services.</param>
    public static bool TryDecorate(this IServiceCollection services, DecorationStrategy strategy)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the specified type <typeparamref name = "TDecorator"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of the type <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If the <paramref name = "services"/> argument is <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService, TDecorator>(this IServiceCollection services, out DecoratedService<TService> decorated)
        where TDecorator : TService
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the specified type <typeparamref name = "TDecorator"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If the <paramref name = "services"/> argument is <c>null</c>.</exception>
    public static bool TryDecorate<TService, TDecorator>(this IServiceCollection services, [NotNullWhen(true)] out DecoratedService<TService>? decorated)
        where TDecorator : TService
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the specified <paramref name = "decoratorType"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decoratorType">The type to decorate existing services with.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decoratorType"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Type decoratorType, out DecoratedService<object> decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the specified <paramref name = "decoratorType"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decoratorType">The type to decorate existing services with.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decoratorType"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Type decoratorType, [NotNullWhen(true)] out DecoratedService<object>? decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService>(this IServiceCollection services, Func<TService, TService> decorator, out DecoratedService<TService> decorated)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate<TService>(this IServiceCollection services, Func<TService, TService> decorator, [NotNullWhen(true)] out DecoratedService<TService>? decorated)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of <typeparamref name = "TService"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate<TService>(this IServiceCollection services, Func<TService, IServiceProvider, TService> decorator, out DecoratedService<TService> decorated)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of type <typeparamref name = "TService"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <typeparam name = "TService">The type of services to decorate.</typeparam>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>
    /// or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate<TService>(this IServiceCollection services, Func<TService, IServiceProvider, TService> decorator, [NotNullWhen(true)] out DecoratedService<TService>? decorated)
        where TService : notnull
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Func<object, object> decorator, out DecoratedService<object> decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Func<object, object> decorator, [NotNullWhen(true)] out DecoratedService<object>? decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no service of the specified <paramref name = "serviceType"/> has been registered.</exception>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, Type serviceType, Func<object, IServiceProvider, object> decorator, out DecoratedService<object> decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services of the specified <paramref name = "serviceType"/>
    /// using the <paramref name = "decorator"/> function.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "serviceType">The type of services to decorate.</param>
    /// <param name = "decorator">The decorator function.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "ArgumentNullException">If either the <paramref name = "services"/>,
    /// <paramref name = "serviceType"/> or <paramref name = "decorator"/> arguments are <c>null</c>.</exception>
    public static bool TryDecorate(this IServiceCollection services, Type serviceType, Func<object, IServiceProvider, object> decorator, [NotNullWhen(true)] out DecoratedService<object>? decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services using the specified <paramref name = "strategy"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "strategy">The strategy for decorating services.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    /// <exception cref = "DecorationException">If no registered service matched the specified <paramref name = "strategy"/>.</exception>
    public static IServiceCollection Decorate(this IServiceCollection services, DecorationStrategy strategy, out DecoratedService<object> decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Decorates all registered services using the specified <paramref name = "strategy"/>.
    /// </summary>
    /// <param name = "services">The services to add to.</param>
    /// <param name = "strategy">The strategy for decorating services.</param>
    /// <param name = "decorated">A handle to the service which was decorated. Using this, the service can be retrieved from the service provider via
    /// <see cref = "ServiceProviderExtensions.GetRequiredDecoratedService{TService}(IServiceProvider, DecoratedService{TService})"/>.</param>
    public static bool TryDecorate(this IServiceCollection services, DecorationStrategy strategy, [NotNullWhen(true)] out DecoratedService<object>? decorated)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Returns <c>true</c> if the specified service is decorated.
    /// </summary>
    /// <param name = "descriptor">The service descriptor.</param>
    public static bool IsDecorated(this ServiceDescriptor descriptor)
    {
        throw new System.NotImplementedException();
    }

    private static string? GetDecoratorKey(ServiceDescriptor descriptor)
    {
        throw new System.NotImplementedException();
    }
}