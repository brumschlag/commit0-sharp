namespace Polly;
/// <summary>
/// Class that represents a void result.
/// </summary>
internal sealed class VoidResult
{
    private VoidResult()
    {
        throw new System.NotImplementedException();
    }

    public static readonly VoidResult Instance = new();
    public override string ToString()
    {
        throw new System.NotImplementedException();
    }
}