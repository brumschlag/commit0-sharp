using System;
using System.Linq;
using System.Reflection;

namespace MediatR.Licensing;
internal static class BuildInfo
{
    public static DateTimeOffset? BuildDate { get; } = GetBuildDate();

    private static DateTimeOffset? GetBuildDate()
    {
        throw new System.NotImplementedException();
    }
}