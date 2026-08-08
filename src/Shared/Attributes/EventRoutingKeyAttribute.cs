namespace Shared.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class EventRoutingKeyAttribute : Attribute
{
    public string RoutingKey { get; }

    public EventRoutingKeyAttribute(string routingKey)
    {
        RoutingKey = routingKey;
    }
}