using MediatR.NotificationPublishers;
using Microsoft.Extensions.DependencyInjection;

namespace MediatR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Wrappers;

/// <summary>
/// Default mediator implementation relying on single- and multi instance delegates for resolving handlers.
/// </summary>
public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly INotificationPublisher _publisher;
    private static readonly ConcurrentDictionary<Type, RequestHandlerBase> _requestHandlers = new();
    private static readonly ConcurrentDictionary<Type, NotificationHandlerWrapper> _notificationHandlers = new();
    private static readonly ConcurrentDictionary<Type, StreamRequestHandlerBase> _streamRequestHandlers = new();
    /// <summary>
    /// Initializes a new instance of the <see cref = "Mediator"/> class.
    /// </summary>
    /// <param name = "serviceProvider">Service provider. Can be a scoped or root provider</param>
    public Mediator(IServiceProvider serviceProvider) : this(serviceProvider, new ForeachAwaitPublisher())
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref = "Mediator"/> class.
    /// </summary>
    /// <param name = "serviceProvider">Service provider. Can be a scoped or root provider</param>
    /// <param name = "publisher">Notification publisher. Defaults to <see cref = "ForeachAwaitPublisher"/>.</param>
    public Mediator(IServiceProvider serviceProvider, INotificationPublisher publisher)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Gets or sets the license key. You can find your license key in your <a href="https://luckypennysoftware.com/account">account</a>.
    /// </summary>
    public static string? LicenseKey { get; set; }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
        where TRequest : IRequest
    {
        throw new System.NotImplementedException();
    }

    public Task<object?> Send(object request, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        throw new System.NotImplementedException();
    }

    public Task Publish(object notification, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Override in a derived class to control how the tasks are awaited. By default the implementation calls the <see cref = "INotificationPublisher"/>.
    /// </summary>
    /// <param name = "handlerExecutors">Enumerable of tasks representing invoking each notification handler</param>
    /// <param name = "notification">The notification being published</param>
    /// <param name = "cancellationToken">The cancellation token</param>
    /// <returns>A task representing invoking all handlers</returns>
    protected virtual Task PublishCore(IEnumerable<NotificationHandlerExecutor> handlerExecutors, INotification notification, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    private Task PublishNotification(INotification notification, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }

    public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
    {
        throw new System.NotImplementedException();
    }
}