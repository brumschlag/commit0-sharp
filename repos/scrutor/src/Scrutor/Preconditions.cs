using System;
using System.Diagnostics;
using JetBrains.Annotations;

namespace Scrutor;
[DebuggerStepThrough]
internal static class Preconditions
{
    [ContractAnnotation("value:null => halt")]
    public static T NotNull<T>([NoEnumeration] T value, [InvokerParameterName] string parameterName)
        where T : class
    {
        throw new System.NotImplementedException();
    }

    [ContractAnnotation("value:null => halt")]
    public static string NotEmpty(string value, [InvokerParameterName] string parameterName)
    {
        throw new System.NotImplementedException();
    }

    public static TEnum IsDefined<TEnum>(TEnum value, [InvokerParameterName] string parameterName)
        where TEnum : struct, Enum
    {
        throw new System.NotImplementedException();
    }
}