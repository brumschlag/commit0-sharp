using System;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;
internal static class ServiceDescriptorExtensions
{
    public static ServiceDescriptor WithImplementationFactory(this ServiceDescriptor descriptor, Func<IServiceProvider, object?, object> implementationFactory)
    {
        throw new System.NotImplementedException();
    }

    public static ServiceDescriptor WithServiceKey(this ServiceDescriptor descriptor, string serviceKey)
    {
        throw new System.NotImplementedException();
    }

    private static ServiceDescriptor ReplaceServiceKey(ServiceDescriptor descriptor, string serviceKey)
    {
        throw new System.NotImplementedException();
    }

    private static ServiceDescriptor AddServiceKey(ServiceDescriptor descriptor, string serviceKey)
    {
        throw new System.NotImplementedException();
    }

    private static Func<IServiceProvider, object?, object> DiscardServiceKey(Func<IServiceProvider, object> factory)
    {
        throw new System.NotImplementedException();
    }
}