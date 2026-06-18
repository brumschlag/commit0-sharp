namespace Polly.Utils;
#pragma warning disable CA1031 // Do not catch general exception types

internal static class DisposeHelper
{
    public static async ValueTask TryDisposeSafeAsync<T>(T value, bool isSynchronous)
    {
        throw new System.NotImplementedException();
    }
}