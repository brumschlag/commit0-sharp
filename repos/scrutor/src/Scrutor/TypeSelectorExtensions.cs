using JetBrains.Annotations;

namespace Scrutor;
[PublicAPI]
public static class TypeSelectorExtensions
{
    public static IServiceTypeSelector FromType<T>(this ITypeSelector selector)
    {
        throw new System.NotImplementedException();
    }

    public static IServiceTypeSelector FromTypes<T1, T2>(this ITypeSelector selector)
    {
        throw new System.NotImplementedException();
    }

    public static IServiceTypeSelector FromTypes<T1, T2, T3>(this ITypeSelector selector)
    {
        throw new System.NotImplementedException();
    }
}