using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;
internal class AttributeSelector : ISelector
{
    public AttributeSelector(ISet<Type> types)
    {
        throw new System.NotImplementedException();
    }

    private ISet<Type> Types { get; }

    void ISelector.Populate(IServiceCollection services, RegistrationStrategy? registrationStrategy)
    {
        throw new System.NotImplementedException();
    }

    private static IEnumerable<ServiceDescriptorAttribute> GetDuplicates(IEnumerable<ServiceDescriptorAttribute> attributes)
    {
        throw new System.NotImplementedException();
    }
}