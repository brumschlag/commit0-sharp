using System.Text.Json;

namespace Scrutor.Specs.Bindings;

internal static class HarnessConfig
{
    private static HarnessMetadata? _cached;

    public static HarnessMetadata Load()
    {
        if (_cached is not null)
        {
            return _cached;
        }

        string path = Path.Combine(AppContext.BaseDirectory, "harness.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Harness config not found at {path}. Run scripts/setup.sh scrutor.");
        }

        string json = File.ReadAllText(path);
        _cached = JsonSerializer.Deserialize<HarnessMetadata>(json, JsonSerializerOptions)
            ?? throw new InvalidOperationException("Failed to deserialize harness.json.");

        return _cached;
    }

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}

internal sealed class HarnessMetadata
{
    public string RepoId { get; init; } = "";
    public string RepoName { get; init; } = "";
    public string[] ImplementationPathSegments { get; init; } = [];
    public Dictionary<string, string[]> ReadmeExampleClasses { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
