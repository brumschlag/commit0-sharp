using System;
using System.Collections.Generic;

namespace MediatR.Internal;
internal class ObjectDetails : IComparer<ObjectDetails>
{
    public string Name { get; }
    public string? AssemblyName { get; }
    public string? Location { get; }
    public object Value { get; }
    public Type Type { get; }
    public bool IsOverridden { get; set; }

    public ObjectDetails(object value)
    {
        throw new System.NotImplementedException();
    }

    public int Compare(ObjectDetails? x, ObjectDetails? y)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Compare two objects according to current assembly
    /// </summary>
    /// <param name = "x">First object to compare</param>
    /// <param name = "y">Second object to compare</param>
    /// <returns>
    /// An object has a higher priority if it belongs to the current assembly and the other is not;
    /// If none of the objects belong to the current assembly, they can be considered equal;
    /// If both objects belong to the current assembly, they can't be compared only by this criterion.
    /// </returns>
    private int? CompareByAssembly(ObjectDetails x, ObjectDetails y)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Compare two objects according to current namespace
    /// </summary>
    /// <param name = "x">First object to compare</param>
    /// <param name = "y">Second object to compare</param>
    /// <returns>
    /// An object has a higher priority if it belongs to the current/child namespace and the other is not;
    /// If both objects belong to the current/child namespace, they can be considered equal;
    /// If none of the objects belong to the current/child namespace, they can't be compared by this criterion.
    /// </returns>
    private int? CompareByNamespace(ObjectDetails x, ObjectDetails y)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Compare two objects according to location in the assembly
    /// </summary>
    /// <param name = "x">First object to compare</param>
    /// <param name = "y">Second object to compare</param>
    /// <returns>
    /// An object has a higher priority if it location is part of the current location and the other is not;
    /// If both objects are part of the current location, the closest has higher priority;
    /// If none of the objects are part of the current location, they can be considered equal.
    /// </returns>
    private int CompareByLocation(ObjectDetails x, ObjectDetails y)
    {
        throw new System.NotImplementedException();
    }
}