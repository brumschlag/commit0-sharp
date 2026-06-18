namespace Polly.Simmy.Utils;
internal static class ChaosStrategyHelper
{
    public static async ValueTask<bool> ShouldInjectAsync(ResilienceContext context, Func<InjectionRateGeneratorArguments, ValueTask<double>> injectionRateGenerator, Func<EnabledGeneratorArguments, ValueTask<bool>> enabledGenerator, Func<double> randomizer)
    {
        throw new System.NotImplementedException();
    }

    private static double CoerceInjectionThreshold(double injectionThreshold)
    {
        throw new System.NotImplementedException();
    }
}