using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GherkinGenerator;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Length is < 2 or > 3)
        {
            Console.Error.WriteLine("Usage: GherkinGenerator <test-directory> <spec-markdown> <output-directory>");
            Console.Error.WriteLine("Example: GherkinGenerator ../oracle/scrutor/test/Scrutor.Tests spec/scrutor.md spec/gherkin/scrutor");
            return 1;
        }

        string testDir = Path.GetFullPath(args[0]);
        string specFile = Path.GetFullPath(args[1]);
        string outputDir = Path.GetFullPath(args[2]);

        if (!Directory.Exists(testDir))
        {
            Console.Error.WriteLine($"Test directory not found: {testDir}");
            return 1;
        }

        if (!File.Exists(specFile))
        {
            Console.Error.WriteLine($"Spec file not found: {specFile}");
            return 1;
        }

        Directory.CreateDirectory(outputDir);

        var scenarios = new List<Scenario>();
        foreach (string file in Directory.EnumerateFiles(testDir, "*.cs", SearchOption.AllDirectories))
        {
            string fileName = Path.GetFileName(file);
            if (fileName is "TestBase.cs" or "ServiceCollectionExtensions.cs" or "GlobalUsings.cs")
            {
                continue;
            }

            if (ShouldExcludeFileName(fileName))
            {
                continue;
            }

            string relativePath = Path.GetRelativePath(testDir, file).Replace('\\', '/');
            if (ShouldExcludePath(relativePath))
            {
                continue;
            }

            string text = await File.ReadAllTextAsync(file);
            SyntaxTree tree = CSharpSyntaxTree.ParseText(text, path: file);
            var root = (CompilationUnitSyntax)await tree.GetRootAsync();
            string featureGroupKey = Path.ChangeExtension(relativePath, null);
            scenarios.AddRange(ScenarioExtractor.Extract(root, featureGroupKey));
        }

        string repoName = Environment.GetEnvironmentVariable("COMMIT0_REPO_NAME") ?? "Library";
        string repoId = Environment.GetEnvironmentVariable("COMMIT0_REPO_ID") ?? "repo";

        string specText = await File.ReadAllTextAsync(specFile);
        var specExamples = SpecExampleExtractor.Extract(specText);

        await FeatureWriter.WriteAsync(outputDir, scenarios, specExamples, specFile, repoName, repoId);

        Console.WriteLine($"Generated {scenarios.Count} scenarios and {specExamples.Count} spec examples in {outputDir}");
        return 0;
    }

    private static bool ShouldExcludePath(string relativePath)
    {
        string? excludePaths = Environment.GetEnvironmentVariable("COMMIT0_SCENARIO_EXCLUDE_PATHS");
        if (string.IsNullOrWhiteSpace(excludePaths))
        {
            return false;
        }

        foreach (string prefix in excludePaths.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (relativePath.StartsWith(prefix + "/", StringComparison.Ordinal)
                || relativePath.Equals(prefix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ShouldExcludeFileName(string fileName)
    {
        string? excludes = Environment.GetEnvironmentVariable("COMMIT0_SCENARIO_EXCLUDES");
        if (string.IsNullOrWhiteSpace(excludes))
        {
            return false;
        }

        foreach (string name in excludes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (fileName.Equals(name, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}

internal sealed record Scenario(
    string FeatureGroupKey,
    string FeatureName,
    string FeatureDescription,
    string ClassName,
    string MethodName,
    string Title,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> Steps);

internal static class ScenarioExtractor
{
    public static IReadOnlyList<Scenario> Extract(CompilationUnitSyntax root, string featureGroupKey)
    {
        var scenarios = new List<Scenario>();
        string featureLabel = featureGroupKey.Replace('/', ' ');

        foreach (var type in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            string className = type.Identifier.Text;
            if (!IsTestClassName(className))
            {
                continue;
            }

            string featureName = ToFeatureName(className, featureGroupKey);
            string featureDescription =
                $"Behavior derived from hidden oracle test class {className} ({featureGroupKey}).";

            foreach (var method in type.Members.OfType<MethodDeclarationSyntax>())
            {
                if (!method.AttributeLists.SelectMany(a => a.Attributes)
                    .Any(a => a.Name.ToString() is "Fact" or "FactAttribute"))
                {
                    continue;
                }

                if (IsSkippedFact(method))
                {
                    continue;
                }

                string methodName = method.Identifier.Text;
                string tagGroupKey = GetTagGroupKey(featureGroupKey, className);
                var steps = StepExtractor.Extract(method);
                var tags = new List<string>
                {
                    Tag(tagGroupKey, methodName),
                    CategoryTag(className),
                };

                scenarios.Add(new Scenario(
                    featureGroupKey,
                    featureName,
                    featureDescription,
                    className,
                    methodName,
                    ToScenarioTitle(methodName),
                    tags,
                    steps));
            }
        }

        return scenarios;
    }

    private static string ToFeatureName(string className, string featureGroupKey)
    {
        string stem = Path.GetFileName(featureGroupKey);
        if (!stem.Equals(className, StringComparison.Ordinal))
        {
            return stem.Replace('.', ' ').Replace('_', ' ').Replace('/', ' ');
        }

        string folder = Path.GetDirectoryName(featureGroupKey)?.Replace('\\', '/');
        string baseName = className.EndsWith("Tests", StringComparison.Ordinal)
            ? className[..^5]
            : className;

        return string.IsNullOrEmpty(folder) ? baseName : $"{folder.Replace('/', ' ')} {baseName}";
    }

    private static bool IsTestClassName(string className) =>
        className.EndsWith("Tests", StringComparison.Ordinal)
        || className.EndsWith("Test", StringComparison.Ordinal);

    private static bool IsSkippedFact(MethodDeclarationSyntax method) =>
        method.AttributeLists.SelectMany(list => list.Attributes).Any(attribute =>
        {
            if (attribute.Name.ToString() is not ("Fact" or "FactAttribute"))
            {
                return false;
            }

            return attribute.ArgumentList?.Arguments.Any(argument =>
                argument.NameEquals?.Name.Identifier.Text is "Skip"
                || argument.Expression.ToString().Contains("Skip", StringComparison.Ordinal)) == true;
        });

    private static string GetTagGroupKey(string featureGroupKey, string className)
    {
        string? folder = Path.GetDirectoryName(featureGroupKey)?.Replace('\\', '/');
        return string.IsNullOrEmpty(folder) ? className : $"{folder}/{className}";
    }

    private static string Tag(string featureGroupKey, string methodName) =>
        $"hidden-test:{featureGroupKey}.{methodName}";

    private static string CategoryTag(string className)
    {
        string baseName = className.EndsWith("Tests", StringComparison.Ordinal)
            ? className[..^5]
            : className;
        return Regex.Replace(baseName, "(?<!^)(?=[A-Z])", "-").ToLowerInvariant();
    }

    private static string ToScenarioTitle(string methodName)
    {
        var words = Regex.Split(methodName, "(?<!^)(?=[A-Z])|_")
            .Where(w => w.Length > 0)
            .Select(w => w.ToLowerInvariant());
        return string.Join(' ', words);
    }
}

internal static class StepExtractor
{
    public static IReadOnlyList<string> Extract(MethodDeclarationSyntax method)
    {
        var steps = new List<string>();
        if (method.Body is null)
        {
            steps.Add($"When the test method {method.Identifier.Text} runs");
            steps.Add("Then the expected behavior should occur");
            return steps;
        }

        bool hasGiven = false;
        bool hasWhen = false;

        foreach (var statement in method.Body.Statements)
        {
            switch (statement)
            {
                case LocalDeclarationStatementSyntax local:
                    if (!hasGiven && LooksLikeSetup(local))
                    {
                        steps.Add($"Given {DescribeLocal(local)}");
                        hasGiven = true;
                    }
                    else
                    {
                        steps.Add($"And {DescribeLocal(local)}");
                    }
                    break;

                case ExpressionStatementSyntax expr:
                    string line = expr.Expression.ToString();
                    if (line.Contains(".Scan(", StringComparison.Ordinal) ||
                        line.Contains(".Decorate(", StringComparison.Ordinal) ||
                        line.Contains(".AddSingleton", StringComparison.Ordinal) ||
                        line.Contains(".AddTransient", StringComparison.Ordinal) ||
                        line.Contains(".AddScoped", StringComparison.Ordinal) ||
                        line.Contains("ConfigureProvider", StringComparison.Ordinal))
                    {
                        steps.Add(hasWhen ? $"And when {Simplify(line)}" : $"When {Simplify(line)}");
                        hasWhen = true;
                    }
                    else if (line.StartsWith("Assert.", StringComparison.Ordinal))
                    {
                        steps.Add(AssertionToStep(line));
                    }
                    break;

                case BlockSyntax block when statement.DescendantNodes().Any(n =>
                    n is InvocationExpressionSyntax inv && inv.Expression.ToString().Contains("Assert.", StringComparison.Ordinal)):
                    foreach (var inner in block.DescendantNodes().OfType<ExpressionStatementSyntax>())
                    {
                        string innerLine = inner.Expression.ToString();
                        if (innerLine.StartsWith("Assert.", StringComparison.Ordinal))
                        {
                            steps.Add(AssertionToStep(innerLine));
                        }
                        else if (innerLine.Contains(".Scan(", StringComparison.Ordinal) ||
                                 innerLine.Contains(".Decorate(", StringComparison.Ordinal))
                        {
                            steps.Add(hasWhen ? $"And when {Simplify(innerLine)}" : $"When {Simplify(innerLine)}");
                            hasWhen = true;
                        }
                    }
                    break;
            }
        }

        if (steps.Count == 0)
        {
            steps.Add($"When {method.Identifier.Text} is executed");
            steps.Add("Then all assertions in the hidden oracle test should pass");
        }

        return steps;
    }

    private static bool LooksLikeSetup(LocalDeclarationStatementSyntax local) =>
        local.Declaration.Variables.Any(v =>
            v.Identifier.Text is "Collection" or "collection" or "provider" or "services");

    private static string DescribeLocal(LocalDeclarationStatementSyntax local)
    {
        string names = string.Join(", ", local.Declaration.Variables.Select(v => v.Identifier.Text));
        string type = local.Declaration.Type.ToString();
        if (type.Contains("ServiceCollection", StringComparison.Ordinal))
        {
            return "an empty service collection";
        }

        if (type.Contains("ServiceProvider", StringComparison.Ordinal))
        {
            return "a configured service provider";
        }

        return $"local {names} of type {type}";
    }

    private static string AssertionToStep(string assertion)
    {
        if (assertion.StartsWith("Assert.Throws<", StringComparison.Ordinal))
        {
            string exType = Between(assertion, "Assert.Throws<", ">");
            return $"Then an {exType} should be thrown";
        }

        if (assertion.StartsWith("Assert.Equal(", StringComparison.Ordinal))
        {
            return $"Then {Simplify(assertion)}";
        }

        if (assertion.StartsWith("Assert.Single(", StringComparison.Ordinal))
        {
            return $"Then {Simplify(assertion)}";
        }

        if (assertion.StartsWith("Assert.All(", StringComparison.Ordinal))
        {
            return $"Then all items should satisfy {Simplify(assertion)}";
        }

        if (assertion.StartsWith("Assert.IsType<", StringComparison.Ordinal))
        {
            string type = Between(assertion, "Assert.IsType<", ">");
            return $"Then the resolved instance should be of type {type}";
        }

        if (assertion.StartsWith("Assert.NotNull(", StringComparison.Ordinal))
        {
            return "Then the result should not be null";
        }

        if (assertion.StartsWith("Assert.Null(", StringComparison.Ordinal))
        {
            return "Then the result should be null";
        }

        if (assertion.StartsWith("Assert.True(", StringComparison.Ordinal))
        {
            return $"Then {Simplify(assertion)}";
        }

        if (assertion.StartsWith("Assert.Empty(", StringComparison.Ordinal))
        {
            return $"Then {Simplify(assertion)}";
        }

        return $"Then {Simplify(assertion)}";
    }

    private static string Simplify(string code) =>
        code.Replace("Collection", "the service collection", StringComparison.Ordinal)
            .Replace("typeof(", "type ", StringComparison.Ordinal)
            .Replace(")", "", StringComparison.Ordinal)
            .Replace("services =>", "with configuration:", StringComparison.Ordinal)
            .Replace("scan =>", "with scan configuration:", StringComparison.Ordinal);

    private static string Between(string text, string start, string end)
    {
        int i = text.IndexOf(start, StringComparison.Ordinal);
        if (i < 0)
        {
            return "exception";
        }

        i += start.Length;
        int j = text.IndexOf(end, i, StringComparison.Ordinal);
        return j < 0 ? text[i..] : text[i..j];
    }
}

internal static class SpecExampleExtractor
{
    public static IReadOnlyList<SpecExample> Extract(string markdown)
    {
        var examples = new List<SpecExample>();
        var matches = Regex.Matches(markdown, @"###?\s*(.+)\r?\n(?:[^\n`]*\r?\n)*?```csharp\r?\n([\s\S]*?)```", RegexOptions.Multiline);

        int index = 1;
        foreach (Match match in matches)
        {
            string heading = match.Groups[1].Value.Trim();
            string code = match.Groups[2].Value.Trim();
            examples.Add(new SpecExample(
                Slug(heading),
                heading,
                code,
                index++));
        }

        return examples;
    }

    private static string Slug(string heading) =>
        Regex.Replace(heading.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
}

internal sealed record SpecExample(string Slug, string Heading, string Code, int Index);

internal static class FeatureWriter
{
    public static async Task WriteAsync(
        string outputDir,
        IReadOnlyList<Scenario> scenarios,
        IReadOnlyList<SpecExample> specExamples,
        string specFile,
        string repoName,
        string repoId)
    {
        await WriteOverviewAsync(outputDir, specFile, scenarios.Count, specExamples.Count, repoName, repoId);

        if (specExamples.Count > 0)
        {
            await WriteSpecExamplesAsync(outputDir, specExamples, repoName);
        }

        foreach (var group in scenarios.GroupBy(s => s.FeatureGroupKey).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            string fileName = $"{OrderPrefix(group.Key, scenarios)}{KebabPath(group.Key)}.feature";
            await WriteFeatureAsync(Path.Combine(outputDir, fileName), group.ToList());
        }
    }

    private static async Task WriteOverviewAsync(
        string outputDir,
        string specFile,
        int scenarioCount,
        int exampleCount,
        string repoName,
        string repoId)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Feature: {repoName} library requirements");
        sb.AppendLine($"  Implement {repoName} to satisfy the visible Gherkin specification.");
        sb.AppendLine("  These Gherkin scenarios are the visible specification for the Commit0-Sharp benchmark.");
        sb.AppendLine("  Hidden xUnit tests in the oracle grade your implementation.");
        sb.AppendLine();
        sb.AppendLine("  Source documents:");
        sb.AppendLine($"    - {Path.GetFileName(specFile)} (human-readable README)");
        sb.AppendLine($"    - {scenarioCount} scenarios generated from hidden oracle tests");
        sb.AppendLine($"    - {exampleCount} examples extracted from the README");
        sb.AppendLine();
        sb.AppendLine($"  @overview @{repoId}");
        sb.AppendLine($"  Scenario: Agent implements {repoName} from Gherkin and spec");
        sb.AppendLine($"    Given the {repoName} skeleton implementation exists");
        sb.AppendLine("    And Gherkin feature files describing expected behavior");
        sb.AppendLine("    When I implement the library to satisfy the scenarios");
        sb.AppendLine("    Then all hidden oracle tests should pass");

        await File.WriteAllTextAsync(Path.Combine(outputDir, "00-overview.feature"), sb.ToString(), new UTF8Encoding(false));
    }

    private static async Task WriteSpecExamplesAsync(string outputDir, IReadOnlyList<SpecExample> examples, string repoName)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Feature: README examples");
        sb.AppendLine($"  Illustrative usage from the upstream {repoName} README.");
        sb.AppendLine();

        foreach (var example in examples)
        {
            if (example.Heading.Contains("license", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            sb.AppendLine($"  @spec @example @{example.Slug}");
            sb.AppendLine($"  Scenario: {example.Heading}");
            sb.AppendLine("    Given the README example");
            sb.AppendLine("    \"\"\"");
            foreach (string line in example.Code.Split('\n'))
            {
                sb.AppendLine($"    {line.TrimEnd()}");
            }
            sb.AppendLine("    \"\"\"");
            sb.AppendLine($"    When I implement {repoName} to support this usage pattern");
            sb.AppendLine("    Then the hidden oracle tests covering this area should pass");
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(Path.Combine(outputDir, "00-readme-examples.feature"), sb.ToString(), new UTF8Encoding(false));
    }

    private static async Task WriteFeatureAsync(string path, IReadOnlyList<Scenario> scenarios)
    {
        var sb = new StringBuilder();
        Scenario first = scenarios[0];
        sb.AppendLine($"Feature: {first.FeatureName}");
        sb.AppendLine($"  {first.FeatureDescription}");
        sb.AppendLine();

        foreach (var scenario in scenarios)
        {
            string tagLine = string.Join(' ', scenario.Tags.Select(t => $"@{t}"));
            sb.AppendLine($"  {tagLine}");
            sb.AppendLine($"  Scenario: {scenario.Title}");
            sb.AppendLine("    When I execute this scenario");
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static string OrderPrefix(string featureGroupKey, IReadOnlyList<Scenario> allScenarios)
    {
        var ordered = allScenarios.Select(s => s.FeatureGroupKey).Distinct().OrderBy(n => n, StringComparer.Ordinal).ToList();
        int index = ordered.IndexOf(featureGroupKey);
        return index < 0 ? "99-" : $"{index + 1:D2}-";
    }

    private static string KebabPath(string featureGroupKey) =>
        string.Join('-', featureGroupKey.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(part => Regex.Split(part, "(?<!^)(?=[A-Z])"))
            .Where(part => part.Length > 0)
            .Select(part => part.ToLowerInvariant()));

    private static string Kebab(string className)
    {
        string baseName = className.EndsWith("Tests", StringComparison.Ordinal)
            ? className[..^5]
            : className;
        return Regex.Replace(baseName, "(?<!^)(?=[A-Z])", "-").ToLowerInvariant();
    }
}
