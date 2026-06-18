namespace Polly.Utils.Pipeline;
internal abstract class BridgeComponentBase(object strategy) : PipelineComponent
{
    private readonly object _strategy = strategy;
    public override ValueTask DisposeAsync()
    {
        throw new System.NotImplementedException();
    }

    protected static Outcome<TTo> ConvertOutcome<TFrom, TTo>(Outcome<TFrom> outcome)
    {
        throw new System.NotImplementedException();
    }
}