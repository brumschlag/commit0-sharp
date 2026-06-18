using System.Reflection;
using Reqnroll;

namespace MediatR.Specs.Bindings;

[Binding]
public sealed class OracleScenarioBindings(ScenarioContext scenarioContext)
{
    [When("I execute this scenario")]
    public async Task ExecuteScenario()
    {
        string? tag = scenarioContext.ScenarioInfo.Tags
            .FirstOrDefault(t => t.StartsWith("hidden-test:", StringComparison.Ordinal));

        if (tag is null)
        {
            throw new InvalidOperationException(
                "Scenario is missing an @hidden-test:ClassName.MethodName tag.");
        }

        string key = tag["hidden-test:".Length..];
        await OracleScenarioInvoker.InvokeAsync(key);
    }
}

internal static class OracleScenarioInvoker
{
    private static readonly Dictionary<string, (Type Type, string Method)> Map = BuildMap();

    public static Task InvokeAsync(string key)
    {
        if (!Map.TryGetValue(key, out var target))
        {
            throw new InvalidOperationException($"No scenario implementation registered for '{key}'.");
        }

        return InvokeAsync(target.Type, target.Method);
    }

    public static async Task InvokeClassAsync(string className)
    {
        foreach (var (key, target) in Map.OrderBy(static e => e.Key, StringComparer.Ordinal))
        {
            if (!target.Type.Name.Equals(className, StringComparison.Ordinal))
            {
                continue;
            }

            await InvokeAsync(target.Type, target.Method);
        }
    }

    public static async Task InvokeAllAsync()
    {
        foreach (var (_, target) in Map.OrderBy(static e => e.Key, StringComparer.Ordinal))
        {
            await InvokeAsync(target.Type, target.Method);
        }
    }

    private static async Task InvokeAsync(Type type, string methodName)
    {
        object instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException($"Could not create scenario type {type.FullName}.");

        MethodInfo? method = type.GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (method is null)
        {
            throw new InvalidOperationException($"Scenario method {methodName} not found on {type.FullName}.");
        }

        if (method.GetParameters().Length > 0)
        {
            throw new InvalidOperationException($"Scenario method {type.FullName}.{methodName} has parameters.");
        }

        object? result = method.Invoke(instance, null);
        if (result is Task task)
        {
            await task;
        }
    }

    private static Dictionary<string, (Type Type, string Method)> BuildMap()
    {
        var map = new Dictionary<string, (Type, string)>(StringComparer.Ordinal);

        foreach (var type in typeof(OracleScenarioInvoker).Assembly.GetTypes())
        {
            if (!IsTestClassName(type.Name))
            {
                continue;
            }

            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (method.GetParameters().Length > 0 || !IsSupportedReturnType(method.ReturnType))
                {
                    continue;
                }

                string featureGroupKey = GetFeatureGroupKey(type);
                string mapKey = $"{featureGroupKey}.{method.Name}";
                if (!GherkinScenarioRegistry.IsTagged(mapKey))
                {
                    continue;
                }

                map[mapKey] = (type, method.Name);
            }
        }

        return map;
    }

    private static bool IsSupportedReturnType(Type returnType) =>
        returnType == typeof(void)
        || returnType == typeof(Task)
        || (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>));

    private static bool IsTestClassName(string className) =>
        className.EndsWith("Tests", StringComparison.Ordinal)
        || className.EndsWith("Test", StringComparison.Ordinal);

    private static string GetFeatureGroupKey(Type type)
    {
        const string scenariosPrefix = ".Specs.Scenarios";
        string? namespaceName = type.Namespace;
        if (namespaceName is null)
        {
            return type.Name;
        }

        int index = namespaceName.IndexOf(scenariosPrefix, StringComparison.Ordinal);
        if (index < 0)
        {
            return type.Name;
        }

        string relativeNamespace = namespaceName[(index + scenariosPrefix.Length)..].TrimStart('.');
        return string.IsNullOrEmpty(relativeNamespace)
            ? type.Name
            : $"{relativeNamespace.Replace('.', '/')}/{type.Name}";
    }
}
