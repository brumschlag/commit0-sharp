namespace MediatR.Internal;
using System;
using System.Collections.Generic;
using System.Linq;

internal static class HandlersOrderer
{
    public static IList<object> Prioritize<TRequest>(IList<object> handlers, TRequest request)
        where TRequest : notnull
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<ObjectDetails> RemoveOverridden(IList<ObjectDetails> handlersData)
    {
        throw new System.NotImplementedException();
    }
}