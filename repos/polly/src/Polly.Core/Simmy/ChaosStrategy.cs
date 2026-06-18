using Polly.Simmy.Utils;

namespace Polly.Simmy;
/// <summary>
/// Base class for chaos strategies.
/// </summary>
public abstract class ChaosStrategy : ResilienceStrategy
{
    private readonly Func<double> _randomizer;
    /// <summary>
    /// Initializes a new instance of the <see cref = "ChaosStrategy"/> class.
    /// </summary>
    /// <param name = "options">The chaos strategy options.</param>
    protected ChaosStrategy(ChaosStrategyOptions options)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Gets the injection rate for a given execution, which the value should be between [0, 1] (inclusive).
    /// </summary>
    internal Func<InjectionRateGeneratorArguments, ValueTask<double>> InjectionRateGenerator { get; }
    /// <summary>
    /// Gets a value that indicates whether or not the chaos strategy is enabled for a given execution.
    /// </summary>
    internal Func<EnabledGeneratorArguments, ValueTask<bool>> EnabledGenerator { get; }

    /// <summary>
    /// Determines whether or not the chaos strategy should be injected based on the injection rate and enabled flag.
    /// </summary>
    /// <param name = "context">The <see cref = "ResilienceContext"/> instance.</param>
    /// <returns>A boolean value that indicates whether or not the chaos strategy should be injected.</returns>
    /// <remarks>Use this method before injecting any chaos strategy to evaluate whether a given chaos strategy needs to be injected during the execution.</remarks>
    protected ValueTask<bool> ShouldInjectAsync(ResilienceContext context)
    {
        throw new System.NotImplementedException();
    }
}