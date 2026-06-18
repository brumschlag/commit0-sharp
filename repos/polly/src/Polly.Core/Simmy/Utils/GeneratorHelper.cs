namespace Polly.Simmy.Utils;
internal sealed class GeneratorHelper<TResult>(Func<int, int> weightGenerator)
{
    private readonly Func<int, int> _weightGenerator = weightGenerator;
    private readonly List<int> _weights = [];
    private readonly List<Func<ResilienceContext, Outcome<TResult>>> _factories = [];
    private int _totalWeight;
    public void AddOutcome(Func<ResilienceContext, Outcome<TResult>> generator, int weight)
    {
        throw new System.NotImplementedException();
    }

    internal Func<ResilienceContext, Outcome<TResult>?> CreateGenerator()
    {
        throw new System.NotImplementedException();
    }
}