using Reqnroll;

namespace Scrutor.Specs.Bindings;

[Binding]
public sealed class MetaScenarioBindings(ScenarioContext scenarioContext)
{
    private static readonly HarnessMetadata Config = HarnessConfig.Load();

    private static readonly string ImplementationPath = Path.GetFullPath(
        Path.Combine([AppContext.BaseDirectory, ..Enumerable.Repeat("..", 6), ..Config.ImplementationPathSegments]));

    private static readonly string FeaturesPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Features"));

    [Given("the (.*) skeleton implementation exists")]
    public void GivenNamedSkeletonImplementation(string repoName)
    {
        if (!Config.RepoName.Equals(repoName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Scenario references {repoName}, but harness is configured for {Config.RepoName}.");
        }

        GivenSkeletonImplementation();
    }

    private void GivenSkeletonImplementation()
    {
        if (!Directory.Exists(ImplementationPath))
        {
            throw new DirectoryNotFoundException(
                $"Expected implementation directory at {ImplementationPath}.");
        }
    }

    [Given("Gherkin feature files describing expected behavior")]
    public void GivenGherkinFeatureFiles()
    {
        if (!Directory.Exists(FeaturesPath) || !Directory.EnumerateFiles(FeaturesPath, "*.feature").Any())
        {
            throw new DirectoryNotFoundException(
                $"Expected Gherkin features in {FeaturesPath}.");
        }
    }

    [Given("the README example")]
    public void GivenReadmeExample(string example)
    {
        _ = example;
    }

    [When("I implement the library to satisfy the scenarios")]
    public void WhenImplementLibraryToSatisfyScenarios()
    {
    }

    [When("I implement (.*) to support this usage pattern")]
    public void WhenImplementNamedLibraryToSupportUsagePattern(string repoName)
    {
        if (!Config.RepoName.Equals(repoName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Scenario references {repoName}, but harness is configured for {Config.RepoName}.");
        }
    }

    [Then("all hidden oracle tests should pass")]
    public async Task ThenAllHiddenOracleTestsShouldPass()
    {
        await OracleScenarioInvoker.InvokeAllAsync();
    }

    [Then("the hidden oracle tests covering this area should pass")]
    public async Task ThenHiddenOracleTestsCoveringThisAreaShouldPass()
    {
        var tags = scenarioContext.ScenarioInfo.Tags;

        foreach (string tag in tags)
        {
            if (Config.ReadmeExampleClasses.TryGetValue(tag, out string[]? classes))
            {
                foreach (string className in classes)
                {
                    await OracleScenarioInvoker.InvokeClassAsync(className);
                }

                return;
            }
        }

        if (tags.Contains("examples", StringComparer.OrdinalIgnoreCase)
            && Config.ReadmeExampleClasses.TryGetValue("examples", out string[]? exampleClasses))
        {
            foreach (string className in exampleClasses)
            {
                await OracleScenarioInvoker.InvokeClassAsync(className);
            }

            return;
        }

        if (tags.Contains("decoration", StringComparer.OrdinalIgnoreCase)
            && tags.Contains("example", StringComparer.OrdinalIgnoreCase)
            && Config.ReadmeExampleClasses.TryGetValue("decoration", out string[]? decorationClasses))
        {
            foreach (string className in decorationClasses)
            {
                await OracleScenarioInvoker.InvokeClassAsync(className);
            }

            return;
        }

        await OracleScenarioInvoker.InvokeAllAsync();
    }
}
