using System.ComponentModel;

namespace Polly.Telemetry;
/// <summary>
/// Resilience telemetry is used by individual resilience strategies to report some important events.
/// </summary>
/// <remarks>
/// For example, the timeout strategy reports "OnTimeout" event when the timeout is reached or "OnRetry" for retry strategy.
/// </remarks>
public sealed class ResilienceStrategyTelemetry
{
    internal ResilienceStrategyTelemetry(ResilienceTelemetrySource source, TelemetryListener? listener)
    {
        throw new System.NotImplementedException();
    }

    internal bool Enabled { get; }
    internal TelemetryListener? Listener { get; }
    internal ResilienceTelemetrySource TelemetrySource { get; }

    /// <summary>
    ///  Sets the source of the telemetry on the provided exception.
    /// </summary>
    /// <param name = "exception">The to-be-set exception.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void SetTelemetrySource(ExecutionRejectedException exception)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Reports an event that occurred in a resilience strategy.
    /// </summary>
    /// <typeparam name = "TArgs">The arguments associated with this event.</typeparam>
    /// <param name = "resilienceEvent">The reported resilience event.</param>
    /// <param name = "context">The resilience context associated with this event.</param>
    /// <param name = "args">The event arguments.</param>
    /// <exception cref = "ArgumentNullException">Thrown when <paramref name = "context"/> is <see langword="null"/>.</exception>
    public void Report<TArgs>(ResilienceEvent resilienceEvent, ResilienceContext context, TArgs args)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Reports an event that occurred in a resilience strategy.
    /// </summary>
    /// <typeparam name = "TArgs">The arguments associated with this event.</typeparam>
    /// <typeparam name = "TResult">The type of the result.</typeparam>
    /// <param name = "resilienceEvent">The reported resilience event.</param>
    /// <param name = "context">The resilience context associated with this event.</param>
    /// <param name = "outcome">The outcome associated with the event.</param>
    /// <param name = "args">The event arguments.</param>
    public void Report<TArgs, TResult>(ResilienceEvent resilienceEvent, ResilienceContext context, Outcome<TResult> outcome, TArgs args)
    {
        throw new System.NotImplementedException();
    }

    internal void Report<TArgs, TResult>(ResilienceEvent resilienceEvent, TArgs args)
        where TArgs : IOutcomeArguments<TResult>
    {
        throw new System.NotImplementedException();
    }
}