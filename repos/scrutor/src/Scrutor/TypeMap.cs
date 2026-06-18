using System;
using System.Collections.Generic;

namespace Scrutor;
internal struct TypeMap
{
    public TypeMap(Type implementationType, IEnumerable<Type> serviceTypes)
    {
        throw new System.NotImplementedException();
    }

    public Type ImplementationType { get; }
    public IEnumerable<Type> ServiceTypes { get; }
}