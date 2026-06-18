namespace Polly.Utils;
// copied from https://raw.githubusercontent.com/dotnet/aspnetcore/53124ab8cbf152f59120982f1c74e802e7970845/src/ObjectPool/src/DefaultObjectPool.cs
internal sealed class ObjectPool<T>
    where T : class
{
    internal static readonly int MaxCapacity = (Environment.ProcessorCount * 2) - 1; // the - 1 is to account for _fastItem
    private readonly Func<T> _createFunc;
    private readonly Func<T, bool> _returnFunc;
    private readonly ConcurrentQueue<T> _items = new();
    private T? _fastItem;
    private int _numItems;
    public ObjectPool(Func<T> createFunc, Func<T, bool> returnFunc)
    {
        throw new System.NotImplementedException();
    }

    public T Get()
    {
        throw new System.NotImplementedException();
    }

    public void Return(T obj)
    {
        throw new System.NotImplementedException();
    }
}