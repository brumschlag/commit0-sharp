namespace Polly;
public abstract partial class ResilienceContextPool
{
    private const bool ContinueOnCapturedContextDefault = false;
    private sealed class SharedPool : ResilienceContextPool
    {
        private readonly ObjectPool<ResilienceContext> _pool = new(static () => new ResilienceContext(), static c => c.Reset());
        public override ResilienceContext Get(ResilienceContextCreationArguments arguments)
        {
            throw new System.NotImplementedException();
        }

        public override void Return(ResilienceContext context)
        {
            throw new System.NotImplementedException();
        }
    }
}