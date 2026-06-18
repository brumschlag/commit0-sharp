namespace Polly.Specs.Bindings;

internal static class GherkinScenarioRegistry
{
    private static readonly HashSet<string> TaggedScenarios = LoadTaggedScenarios(StringComparer.Ordinal);

    public static bool IsTagged(string key) => TaggedScenarios.Contains(key);

    public static IEnumerable<string> TaggedKeys => TaggedScenarios;

    private static HashSet<string> LoadTaggedScenarios(StringComparer comparer)
    {
        var set = new HashSet<string>(comparer);
        string featuresDir = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Features"));

        if (!Directory.Exists(featuresDir))
        {
            return set;
        }

        foreach (string file in Directory.EnumerateFiles(featuresDir, "*.feature"))
        {
            foreach (string line in File.ReadAllLines(file))
            {
                string trimmed = line.Trim();
                const string prefix = "@hidden-test:";
                if (!trimmed.StartsWith(prefix, StringComparison.Ordinal))
                {
                    continue;
                }

                string remainder = trimmed[prefix.Length..];
                int spaceIndex = remainder.IndexOf(' ');
                string key = spaceIndex >= 0 ? remainder[..spaceIndex] : remainder;
                if (!string.IsNullOrEmpty(key))
                {
                    set.Add(key);
                }
            }
        }

        return set;
    }
}
