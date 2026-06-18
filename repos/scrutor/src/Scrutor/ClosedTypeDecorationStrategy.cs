using System;

namespace Scrutor;
internal sealed class ClosedTypeDecorationStrategy : DecorationStrategy
{
    public ClosedTypeDecorationStrategy(Type serviceType, string? serviceKey, Type? decoratorType, Func<object, IServiceProvider, object>? decoratorFactory) : base(serviceType, serviceKey)
    {
        throw new System.NotImplementedException();
    }

    private Type? DecoratorType { get; }
    private Func<object, IServiceProvider, object>? DecoratorFactory { get; }

    protected override bool CanDecorate(Type serviceType)
    {
        throw new System.NotImplementedException();
    }

    public override Func<IServiceProvider, object?, object> CreateDecorator(Type serviceType, string serviceKey)
    {
        throw new System.NotImplementedException();
    }
}