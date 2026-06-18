namespace Scrutor;
public class DecorationException : MissingTypeRegistrationException
{
    public DecorationException(DecorationStrategy strategy) : base(strategy.ServiceType)
    {
        throw new System.NotImplementedException();
    }

    public DecorationStrategy Strategy { get; }
}