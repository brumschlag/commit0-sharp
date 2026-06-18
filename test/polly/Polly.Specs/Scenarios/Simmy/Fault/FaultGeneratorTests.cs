using Polly.Simmy.Fault;

namespace Polly.Specs.Scenarios.Simmy.Fault;

public class FaultGeneratorTests
{
    public void AddException_Generic_Ok()
    {
        var generator = new FaultGenerator();

        generator.AddException<InvalidOperationException>();

        Generate(generator).ShouldBeOfType<InvalidOperationException>();
    }

    public void AddException_Factory_Ok()
    {
        var generator = new FaultGenerator();

        generator.AddException(() => new InvalidOperationException());

        Generate(generator).ShouldBeOfType<InvalidOperationException>();
    }

    public void AddException_FactoryWithResilienceContext_Ok()
    {
        var generator = new FaultGenerator();

        generator.AddException(context =>
        {
            context.ShouldNotBeNull();

            return new InvalidOperationException();
        });

        Generate(generator).ShouldBeOfType<InvalidOperationException>();
    }

    private static Exception? Generate(FaultGenerator generator)
    {
        Func<FaultGeneratorArguments, ValueTask<Exception?>> func = generator;

        return func(
            new FaultGeneratorArguments(
                ResilienceContextPool.Shared.Get(TestCancellation.Token))).AsTask().Result;
    }
}
