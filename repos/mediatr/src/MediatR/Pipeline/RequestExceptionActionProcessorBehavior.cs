namespace MediatR.Pipeline;
using Internal;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Behavior for executing all <see cref = "IRequestExceptionAction{TRequest, TException}"/> instances
///     after an exception is thrown by the following pipeline steps
/// </summary>
/// <typeparam name = "TRequest">Request type</typeparam>
/// <typeparam name = "TResponse">Response type</typeparam>
public class RequestExceptionActionProcessorBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly IServiceProvider _serviceProvider;
    public RequestExceptionActionProcessorBehavior(IServiceProvider serviceProvider)
    {
        throw new System.NotImplementedException();
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<Type> GetExceptionTypes(Type? exceptionType)
    {
        throw new System.NotImplementedException();
    }

    private IEnumerable<(Type ExceptionType, object Action)> GetActionsForException(Type exceptionType, TRequest request)
    {
        throw new System.NotImplementedException();
    }

    private static MethodInfo GetMethodInfoForAction(Type exceptionType)
    {
        throw new System.NotImplementedException();
    }
}