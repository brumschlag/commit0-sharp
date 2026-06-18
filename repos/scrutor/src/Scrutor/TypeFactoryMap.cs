using System;
using System.Collections.Generic;

namespace Scrutor;
internal struct TypeFactoryMap
{
    public TypeFactoryMap(Type implementationType, Func<IServiceProvider, object> implementationFactory, IEnumerable<Type> serviceTypes)
    {
        throw new System.NotImplementedException();
    }

    public Type ImplementationType { get; }
    public Func<IServiceProvider, object> ImplementationFactory { get; }
    public IEnumerable<Type> ServiceTypes { get; }
}