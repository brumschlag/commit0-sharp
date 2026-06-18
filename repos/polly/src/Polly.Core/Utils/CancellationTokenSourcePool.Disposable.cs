namespace Polly.Utils;
internal abstract partial class CancellationTokenSourcePool
{
#if !NET8_0_OR_GREATER
    private sealed class DisposableCancellationTokenSourcePool : CancellationTokenSourcePool
    {
        private readonly TimeProvider _timeProvider;
        public DisposableCancellationTokenSourcePool(TimeProvider timeProvider)
        {
            throw new System.NotImplementedException();
        }

        protected override CancellationTokenSource GetCore(TimeSpan delay)
        {
            throw new System.NotImplementedException();
        }

        public override void Return(CancellationTokenSource source)
        {
            throw new System.NotImplementedException();
        }
    }
#endif
}